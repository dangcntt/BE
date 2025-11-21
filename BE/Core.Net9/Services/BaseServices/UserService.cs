using System.Text;
using Core.Net9.Constant;
using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.Models.BaseModels;
using Core.Net9.ViewModels;
using DefaultRepository.Constant;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.FromBodyModels;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.NghiepVu;
using DefaultRepository.Params.BaseParam;
using MongoDB.Bson;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Exceptions.EResultResponse;
using File = DefaultRepository.Models.BaseModels.File;

namespace Core.Net9.Services.BaseServices
{
    public class UserService : BaseService, IUserService
    {
        private DataContext _context;
        private BaseMongoDang<User, string> BaseMongoDang;
       
        IMongoCollection<User> _collectionUser;
        IMongoCollection<DonVi> _collectionDonVi;
        IMongoCollection<File> _collectionFile;
        private readonly ILoggingService _loggingService;
        private readonly IFileMinioService _fileMinioService;
        private IDonViService _donViService;
        private BaseMongoDang<User, string> UserDeleted;

        public UserService(
            ILoggingService logger,
            IDonViService donViService,
            ILoggingService loggingService,
            DataContext context,
            IHttpContextAccessor contextAccessor,
            IFileMinioService fileMinioService) :
            base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<User, string>(_context.Users);
            _collectionUser = context.Users;
            _loggingService = loggingService;
            _collectionDonVi = context.DonVis;
            _donViService = donViService;
            _collectionFile = context.Files;
            _fileMinioService = fileMinioService;
        }

        public async Task<dynamic> Get()
        {
            return await _context.Users.Find(x => x.IsDeleted != true).ToListAsync();
        }

        public async Task<dynamic> GetById(string id)
        {
             var user = _context.Users.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefault();
             var unitRole  =  _context.UnitRole.Find(x => x.Id == user.UnitRoleId && !x.IsDeleted).FirstOrDefault();
             if (unitRole != null)
                 user.UnitRoleView = new UnitRoleShort(unitRole);
             return user;
        }

        public async Task<dynamic> GetPaging(UserPaging param)
        {
            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");
         
            PagingModel<User> result = new PagingModel<User>();
            var builder = Builders<User>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => !x.IsDeleted && x.DonVi != default));

            if (!String.IsNullOrEmpty(param.DonViId))
            {
                var donVis = _donViService.GetListDonViId(param.DonViId);
                filter = builder.And(filter, builder.In(x => x.DonVi.Id , donVis));
            }

            if (!String.IsNullOrEmpty(param.RoleId))
                filter = builder.And(filter, builder.Eq(x => x.UnitRoleId, param.RoleId));

            if (param.Status != null)
                filter = builder.And(filter, builder.Where(x => x.IsActived == param.Status));

            if (CurrentUser != null && CurrentUser.IsOnlySeeMe)
            {
                filter = builder.And(filter,
                    builder.Where(x => x.UserName.Trim().ToLower().Contains(CurrentUser.UserName.Trim().ToLower())));
            }
            else if (CurrentUser.UnitRoleCode.Equals("LDTPB"))
            {
                if (CurrentUser.PhongBan != null)
                {
                    filter = builder.And(filter,
                        builder.Where(x => x.PhongBan != null && x.DonVi.Id == CurrentUser.DonVi.Id && x.PhongBan.Id == CurrentUser.PhongBan.Id));
                }
                else
                {
                    filter = builder.And(filter,
                        builder.Where(x => x.UserName.Trim().ToLower().Contains(CurrentUser.UserName.Trim().ToLower())));
                }
            }
            else
            {
                if (CurrentUser.DonViIdsByUnitRole != null)
                {
                    filter = builder.And(filter, builder.Or(builder.In(x => x.DonVi.Id, CurrentUser.DonViIds),
                        builder.In(x => x.DonVi.Id, CurrentUser.DonViIdsByUnitRole))
                    );
                }
                else
                {
                    filter = builder.And(filter, builder.In(x => x.DonVi.Id, CurrentUser.DonViIds));
                }
            }

            if (!String.IsNullOrEmpty(param.Content))
                filter = builder.And(filter,
                    builder.Where(x => x.UserName.Trim().ToLower().Contains(param.Content.Trim().ToLower()
                        ) || x.FullName.Trim().ToLower().Contains(param.Content.Trim().ToLower())
                        || x.DonVi.Ten.Trim().ToLower().Contains(param.Content.Trim().ToLower())
                    ));

            string sortBy = nameof(User.CreatedAt);
            var total  = _context.Users.CountDocumentsAsync(filter);
            var data  =  _context.Users.Find(filter)
                .Sort(param.SortDesc
                ?Builders<User>
                    .Sort.Ascending(sortBy)
                : Builders<User>
                        .Sort.Descending(sortBy)
                    )
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            await Task.WhenAll( total , data);
            result.TotalRows = total.Result;
            result.Data = data.Result;
            return result;
        }

        public async Task<dynamic> GetPagingUserIdDeleted(UserPaging param)
        {
            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");

            PagingModel<User> result = new PagingModel<User>();
            var builder = Builders<User>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => x.IsDeleted && x.DonVi != default));

            if (!String.IsNullOrEmpty(param.DonViId))
            {
                var donVis = _donViService.GetListDonViId(param.DonViId);
                filter = builder.And(filter, builder.In(x => x.DonVi.Id , donVis));
            }

            if (param.Status != null)
                filter = builder.And(filter, builder.Where(x => x.IsActived == param.Status));

            if (CurrentUser != null && CurrentUser.IsOnlySeeMe)
            {
                filter = builder.And(filter, builder.Where(x => x.UserName.Trim().ToLower().Contains(CurrentUser.UserName.Trim().ToLower())));
            }
            else if (CurrentUser.UnitRoleCode.Equals("LDTPB"))
            {
                if (CurrentUser.PhongBan != null)
                {
                    filter = builder.And(filter,
                        builder.Where(x => x.PhongBan != null && x.DonVi.Id == CurrentUser.DonVi.Id && x.PhongBan.Id == CurrentUser.PhongBan.Id));
                }
                else
                {
                    filter = builder.And(filter,
                        builder.Where(x => x.UserName.Trim().ToLower().Contains(CurrentUser.UserName.Trim().ToLower())));
                }
            }
            else
            {
                if (CurrentUser.DonViIdsByUnitRole != null)
                {
                    filter = builder.And(filter, builder.Or(builder.In(x => x.DonVi.Id, CurrentUser.DonViIds),
                        builder.In(x => x.DonVi.Id, CurrentUser.DonViIdsByUnitRole))
                    );
                }
                else
                {
                    filter = builder.And(filter, builder.In(x => x.DonVi.Id, CurrentUser.DonViIds));
                }
            }

            if (!String.IsNullOrEmpty(param.Content))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.UserName.Trim().ToLower().Contains(param.Content.Trim().ToLower()
                        ) || x.FullName.Trim().ToLower().Contains(param.Content.Trim().ToLower())
                          || x.DonVi.Ten.Trim().ToLower().Contains(param.Content.Trim().ToLower())
                    ));
            }

            string sortBy = nameof(User.CreatedAt);
            var total  = _context.Users.CountDocumentsAsync(filter);
            var data  =  _context.Users.Find(filter)
                .Sort(param.SortDesc
                ?Builders<User>
                    .Sort.Ascending(sortBy)
                : Builders<User>
                        .Sort.Descending(sortBy)
                     )
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            await Task.WhenAll( total , data);
            result.TotalRows = total.Result;
            result.Data = data.Result;
            return result;
        }

        public async Task<dynamic> GetByUserName(string userName)
        {
            var user =    _context.Users.Find(x => x.Id == userName && !x.IsDeleted).FirstOrDefault();
            var unitRole  =  _context.UnitRole.Find(x => x.Id == user.UnitRoleId && !x.IsDeleted).FirstOrDefault();
            user.UnitRoleView = new UnitRoleShort(unitRole);
            return user;
        }

        public async Task<dynamic> GetByEmail(string email)
        {
            var user =    _context.Users.Find(x => x.UserName == email && !x.IsDeleted).FirstOrDefault();
            var unitRole  =  _context.UnitRole.Find(x => x.Id == user.UnitRoleId && !x.IsDeleted).FirstOrDefault();
            user.UnitRoleView = new UnitRoleShort(unitRole);
            return user;
        }

        public async Task<dynamic> Create(User model)
        {
            if (model == default ||  model.UserName == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            if (FormatterString.HasDiacritics(model.UserName))
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("UserName không được có dấu.");

            if (model.UnitRoleView == null  || model.DonVi == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Thiếu thông tin đơn vị hoặc vai trò không thể tạo tài khoản.");

            if (model.UnitRoleView != null && model.UnitRoleView.Code == "ND" && model.IdCBCC == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Vui lòng chọn cán bộ ứng với tài khoản này.");

            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");

            var userName = FormatterString.ConvertToUserName(model.UserName.Normalize());
            var checkName = _context.Users.Find(x => !x.IsDeleted && x.UserName == userName )
                .FirstOrDefault();

            if (checkName != default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage($"Tên tài khoản {checkName.UserName} đã tồn tại.");

            var entity = new User
            {
                UserName = userName,
                Email = model.Email,
                IdCBCC = model.IdCBCC,
                FullName = model.FullName,
                CreatedAt = DateTime.Now,
                CreatedBy = CurrentUserName,
                IsVerified = model.IsVerified,
                IsSyncPasswordSuccess = model.IsSyncPasswordSuccess,
                IsActived = model.IsActived,
            };

            var donVi = _context.DonVis.Find(x => !x.IsDeleted && x.Id == model.DonVi.Id).FirstOrDefault();
            model.DonVi = new DonViShort(donVi);
            if (model.DonVi != default && model.UnitRoleView != default)
            {
                entity.UnitRoleId = model.UnitRoleView.Id;
                entity.UnitRoleCode = model.UnitRoleView.Code;
                entity.LevelUnitRole = model.UnitRoleView.Level;
                entity.IsOnlySeeMe = model.UnitRoleView.IsOnlySeeMe;
                if (model.DonViIds == default)
                    entity.DonViIds = new List<string>();

                if (model.UnitTreeRange == default)
                    entity.UnitTreeRange = new List<DonViShort>();

                if (model.UnitRoleView.IsOnlySeeMe == true)
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds.Add(model.DonVi.Id);
                    if (model.DonViIdsByUnitRole == default)
                        entity.DonViIdsByUnitRole = new List<string>();

                    entity.DonViIdsByUnitRole.Add(model.DonVi.Id);
                }
                else
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds = _donViService.GetListDonViId(model.DonVi.Id);
                    if (model.UnitRoleView.DonViIds != default)
                    {
                        if (model.DonViIdsByUnitRole == default)
                            entity.DonViIdsByUnitRole = new List<string>();

                        entity.DonViIdsByUnitRole.AddRange(model.UnitRoleView.DonViIds);
                    }

                }
                if (model.UnitRoleView.UnitUsing !=  null && model.UnitRoleView.UnitUsing.Count > 0 )
                {
                        entity.UnitTreeRange.AddRange(model.UnitRoleView.DonVis);
                }
                else
                {
                    entity.UnitTreeRange.Add(model.DonVi);
                }
            }
            byte[] passwordHash, passwordSalt;
            if (string.IsNullOrEmpty(model.Password))
                model.Password = DefaultPassword.Password;

            PasswordExtensions.CreatePasswordHash(model.Password, out passwordHash, out passwordSalt);
            entity.PasswordHash = passwordHash;
            entity.PasswordSalt = passwordSalt;
            var result = await BaseMongoDang.CreateAsync(entity);

            if (result.Entity.Id == default || !result.Success)
            {
                await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.CREATED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.CREATE_FAILURE + " tài khoản " + entity.UserName)
                    .WithBsonElementId(entity.IdCBCC)
                    .WithBsonElementValue(entity.ToJson())
                    .SaveChanges();
                return null;
            }
            await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.CREATED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.CREATE_SUCCESS + " tài khoản " + model.UserName)
                .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                .WithBsonElementValue(entity.ToJson()).SaveChanges();
            await UpdateRole(entity);
            return entity;
        }

        public async Task<dynamic> CreateSyncLocal(UserSyncLocalShort model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var checkName = _context.Users.Find(x => x.UserName == model.UserName && x.IsDeleted != true)
                .FirstOrDefault();
            if (checkName != default)
                return new MessageModel(null , "Tạo cán bộ thất bại email tài khoản đã tồn tại trong danh mục tài khoản !");
            
            if (model.Roles == null || model.Roles.Equals(""))
                return new MessageModel(null, "Tạo cán bộ thất bại tài khoản không có quyền !");
            
            var entity = new User()
            {
                UserName = model.UserName,
                FullName = model.FullName,
                CreatedAt = DateTime.Now,
                IsVerified = false,
                IsSyncPasswordSuccess = true,
                IsActived = true,
            };
            var role = new UnitRole();
            if (model.Roles.Equals("unitadmin"))
            {
                role = _context.UnitRole.Find(x => x.Code == "LDTDV").FirstOrDefault();
            } 
            else if (model.Roles.Equals("sysadmin"))
            {
                role = _context.UnitRole.Find(x => x.Code == "ADMIN").FirstOrDefault();
            }
            else
            {
                role = _context.UnitRole.Find(x => x.Code == "ND").FirstOrDefault();
            }

            if (model.DonVi != default && role != default)
            {
                entity.UnitRoleId = role.Id;
                entity.UnitRoleCode = role.Code;
                entity.LevelUnitRole = role.Level;
                entity.IsOnlySeeMe = role.IsOnlySeeMe;
                if (role.IsOnlySeeMe == true)
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds.Add(model.DonVi.Id);
                    entity.DonViIdsByUnitRole.Add(model.DonVi.Id);
                }
                else
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds = _donViService.GetListDonViId(model.DonVi.Id);
                    if (role.DonViIds != default)
                        entity.DonViIdsByUnitRole.AddRange(role.DonViIds);
                }

                if (role.UnitUsing !=  null && role.UnitUsing.Count > 0 )
                {
                        entity.UnitTreeRange.AddRange(role.DonVis);
                }
                else
                {
                    entity.UnitTreeRange.Add(model.DonVi);
                }
            }
            byte[] passwordHash, passwordSalt;
            PasswordExtensions.CreatePasswordHash(DefaultPassword.Password, out passwordHash, out passwordSalt);
            entity.PasswordHash = passwordHash;
            entity.PasswordSalt = passwordSalt;
            var result = await BaseMongoDang.CreateAsync(entity);
            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);
            return entity;
        }

        public async Task<MessageModel> CreateByEmailCBCC(User model)
        {
            if (model == default || model.UserName == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var checkName = _context.Users.Find(x => x.Email == model.Email && !x.IsDeleted)
                .FirstOrDefault();

            if (checkName != default)
                return new MessageModel(null , "Tạo cán bộ thất bại email tài khoản đã tồn tại trong danh mục tài khoản !");

            if (model.UnitRoleView == null  || model.DonVi == default)
                return new MessageModel(null, "Tạo cán bộ thất bại tài khoản không có đơn vị hoặc chưa phân quyền !");
            
            var entity = new User
            {
                UserName = model.UserName,
                FullName = model.FullName,
                CreatedAt = DateTime.Now,
                CreatedBy = CurrentUserName,
                Email = model.Email,
                IsVerified = model.IsVerified,
                IsSyncPasswordSuccess = model.IsSyncPasswordSuccess,
                IsActived = model.IsActived,
                PhongBan = model.PhongBan
            };

            if (model.DonVi != default && model.UnitRoleView != default)
            {
                entity.UnitRoleId = model.UnitRoleView.Id;
                entity.UnitRoleCode = model.UnitRoleView.Code;
                entity.LevelUnitRole = model.UnitRoleView.Level;
                entity.IsOnlySeeMe = model.UnitRoleView.IsOnlySeeMe;
                if (model.DonViIds == default)
                    entity.DonViIds = new List<string>();

                if (model.UnitTreeRange == default)
                    entity.UnitTreeRange = new List<DonViShort>();

                if (model.UnitRoleView.IsOnlySeeMe == true)
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds.Add(model.DonVi.Id);
                    if (model.DonViIdsByUnitRole == default)
                        entity.DonViIdsByUnitRole = new List<string>();

                    entity.DonViIdsByUnitRole.Add(model.DonVi.Id);
                }
                else
                {
                    entity.DonVi = model.DonVi;
                    entity.DonViIds = _donViService.GetListDonViId(model.DonVi.Id);
                    if (model.UnitRoleView.DonViIds != default)
                    {
                        if (model.DonViIdsByUnitRole == default)
                            entity.DonViIdsByUnitRole = new List<string>();

                        entity.DonViIdsByUnitRole.AddRange(model.UnitRoleView.DonViIds);
                    }

                }
                if (model.UnitRoleView.UnitUsing !=  null && model.UnitRoleView.UnitUsing.Count > 0 )
                {
                    entity.UnitTreeRange.AddRange(model.UnitRoleView.DonVis);
                }
                else
                {
                    entity.UnitTreeRange.Add(model.DonVi);
                }
            }
            byte[] passwordHash, passwordSalt;
            if (string.IsNullOrEmpty(model.Password))
                model.Password = DefaultPassword.Password;

            PasswordExtensions.CreatePasswordHash(model.Password, out passwordHash, out passwordSalt);
            entity.PasswordHash = passwordHash;
            entity.PasswordSalt = passwordSalt;

            var result = await BaseMongoDang.CreateAsync(entity);
            if (result.Entity.Id == default || !result.Success)
                return new MessageModel(null, "Lỗi tạo tài khoản !");

            return new MessageModel(entity, null);
        }


        public async Task<dynamic> Update(User model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            if (model.Password != null)
            {
                if (FormatterString.HasDiacritics(model.Password))
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Passworld không được có dấu hoặc khoảng cách.");
            }

            var userName = FormatterString.ConvertToUserName(model.UserName.Normalize());
            var checkName = _context.Users.Find(x => !x.IsDeleted && x.UserName == userName && x.Id != model.Id).FirstOrDefault();
            if (checkName != default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage($"Tên tài khoản {checkName.UserName} đã tồn tại.");

            var entity = _context.Users.Find(x => x.Id == model.Id).FirstOrDefault();

            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            entity.UserName = model.UserName;
            entity.FullName = model.FullName;
            entity.Avatar = model.Avatar;
            // entity.Roles = model.Roles;
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            entity.IsVerified = model.IsVerified;
            entity.IsSyncPasswordSuccess = model.IsSyncPasswordSuccess;
            entity.IsActived = model.IsActived;
            if (model.DonVi != default)
            {
                if (model.DonVi.Id != entity.DonVi.Id)
                {
                    entity.DonVi = model.DonVi;
                        entity.DonViIds = _donViService.GetListDonViId(model.DonVi.Id);
                }
            }
            if ((string.IsNullOrEmpty(model.Password) && !string.IsNullOrEmpty(model.OldPassword)) ||
                (!string.IsNullOrEmpty(model.Password) && string.IsNullOrEmpty(model.OldPassword)))
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("MẬT KHẨU CŨ VÀ MẬT KHẨU MỚI KHÔNG ĐƯỢC BỎ TRỐNG");
            }
            if(!string.IsNullOrEmpty(model.Password) && !string.IsNullOrEmpty(model.OldPassword))
            {
                
                if ( !PasswordExtensions.VerifyPasswordHash(model.OldPassword, entity.PasswordHash, entity.PasswordSalt))
                {
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("MẬT KHẨU CŨ SAI. VUI LÒNG KIỂM TRA LẠI MẬT KHẨU !");
                }
                if (model.Password.Equals(DefaultPassword.Password))
                    {
                        throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage("KHÔNG ĐƯỢC ĐỔI MẬT KHẨU MẶC ĐỊNH DefaultPassword.Password");
                }
                if (OldPassword.Password.Contains(model.Password))
                {
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage("MẬT KHẨU NÀY PHỔ BIẾN - DỄ BỊ XÂM NHẬP, VUI LÒNG CHỌN MẬT KHẨU KHÁC");
                }
                byte[] passwordHash, passwordSalt;
                PasswordExtensions.CreatePasswordHash(model.Password, out passwordHash, out passwordSalt);
                entity.PasswordHash = passwordHash;
                entity.PasswordSalt = passwordSalt;
            }
    

            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
            {
                await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.UPDATED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.UPDATE_FAILURE + " tài khoản " + entity.UserName)
                    .WithNameActionResult(DefaultMessage.PASSWORD)
                    .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                    .WithBsonElementValue(entity.ToJson())
                    .SaveChanges();
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.UPDATED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithNameActionResult(DefaultMessage.PASSWORD)
                .WithContent(DefaultMessage.UPDATE_SUCCESS + $" tài khoản {model.UserName} với FullName {model.FullName} và password {model.Password} ")
                .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                .WithBsonElementValue(entity.ToJson()).SaveChanges();
            return entity;
        }

        public async Task<dynamic> UpdateRole(User model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var userName = FormatterString.ConvertToUserName(model.UserName.Normalize());
            var checkName = _context.Users.Find(x => !x.IsDeleted && x.UserName == userName && x.Id != model.Id).FirstOrDefault();
            if (checkName != default)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage($"Tên tài khoản {checkName.UserName} đã tồn tại.");
            }

            var user = _context.Users.Find(x => x.UserName == model.UserName).FirstOrDefault();
            if (user == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            var unitRole = _context.UnitRole.Find(x => x.Id == model.UnitRoleId && !x.IsDeleted ).FirstOrDefault();
            if (unitRole == default)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            }
            user.UnitRoleId = unitRole.Id;
            user.UnitRoleCode = unitRole.Code;
            user.LevelUnitRole = unitRole.Level;
            user.IsOnlySeeMe = unitRole.IsOnlySeeMe;
            user.UnitTreeRange.Clear();
            user.DonViIdsByUnitRole = new List<string>();
            if (unitRole != null && unitRole.DonVis.Count > 0)
            {
                foreach (var item in unitRole.DonVis)
                {
                    var check = user.UnitTreeRange.Where(x => x.Id == item.Id).FirstOrDefault();
                    if (check == null)
                    {
                        user.UnitTreeRange.Add(item);
                    }
                }
                user.DonViIdsByUnitRole = unitRole.DonViIds;
            }
            else
            {
                user.DonViIdsByUnitRole.Clear();
            }

            var listId = CheckChildDV(user.DonVi).Result;
            if (listId != null && listId.Count > 0)
            {
                bool check = false;
                foreach (var item in user.UnitTreeRange)
                {
                    check = listId.Contains(item.Id);
                }
                if (!check)
                {
                    user.UnitTreeRange.Add(user.DonVi);
                }
            }

            if (user.UnitTreeRange.Count == 0)
            {
                user.UnitTreeRange.Add(user.DonVi);
            }

            user.ModifiedBy = CurrentUserName;
            user.ModifiedAt = DateTime.Now;
            var result = await BaseMongoDang.UpdateAsync(user);
            if (!result.Success)
            {
                await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.UPDATED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.UPDATE_FAILURE + " tài khoản " + model.UserName)
                    .WithBsonElementId(user.IdCBCC != null ? user.IdCBCC : user.Id)
                    .WithBsonElementValue(model.ToJson())
                    .SaveChanges();
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.UPDATED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.UPDATE_SUCCESS + " tài khoản " + model.UserName)
                .WithBsonElementId(user.IdCBCC != null ? user.IdCBCC : user.Id)
                .WithBsonElementValue(user.ToJson()).SaveChanges();
            return user;
        }

        public async Task<dynamic> LockAccount(IdLockAccountFromBodyModel model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Users.Find(x => x.Id == model.Id).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            var filter = Builders<User>.Filter.Where(x => x.Id == model.Id);
            var update = Builders<User>.Update
                .Set(x => x.IsActived,model.IsLock);
            
            var result = await  _context.Users.UpdateOneAsync(filter, update);
            if (result.MatchedCount == 0 )
            {
                await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.LOCKACCOUNT.ToString())
                    .WithContent(DefaultMessage.UPDATE_FAILURE + $" khóa tài khoản thất bại {entity.UserName} ")
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                    .SaveChanges();
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.LOCKACCOUNT.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.UPDATE_SUCCESS + " tài khoản " + entity.UserName)
                .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                .SaveChanges();
            return entity;
        }

        public async Task<dynamic> ChangeDonVi(string id , DonViShort donViShort , PhongBanModelShort phongBanShort)
        {
            if (id == default && donViShort == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Users.Find(x => x.IdCBCC == id).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            entity.DonVi = donViShort;
            entity.PhongBan = phongBanShort;
            entity.DonViIds = _donViService.GetListDonViId(donViShort.Id);
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            return entity;
        }

        private async Task<List<string>> CheckChildDV(DonViShort donViShort)
        {
            var donVi = _context.DonVis.Find(x => x.IsDeleted == false && x.Id == donViShort.Id)
                .FirstOrDefault();
            var list = new List<String>();
            GetLoopItemCoQuan(ref list, donVi.DonViCha);
            return list;
        }

        private List<string> GetLoopItemCoQuan(ref List<string> list, string id)
        {
            try
            {
                var parent = _context.DonVis.Find(x => x.IsDeleted == false && x.Id == id)
                    .FirstOrDefault();
                if (parent != null)
                {
                    list.Add(parent.Id);
                    GetLoopItemCoQuan(ref list, parent.DonViCha);
                }
                return null;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
            }
            return null;
        }

        public async Task<dynamic> ResetPassword(IdFromBodyModel id)
        {
            if (id == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Users.Find(x => x.Id == id.Id).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            byte[] passwordHash, passwordSalt;
            string listChar = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%&";
            StringBuilder newPass = new StringBuilder(10);
            Random randomPass = new Random();
            for (int i = 0; i < 10; i++)
            {
                newPass.Append(listChar[randomPass.Next(listChar.Length)]);
            }
            if (newPass == null || newPass.Equals(""))
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                   .WithMessage("Lỗi trong quá trình tạo mật khẩu mới.");

            Console.WriteLine(newPass.ToString());
            PasswordExtensions.CreatePasswordHash(newPass.ToString(), out passwordHash, out passwordSalt);
            entity.PasswordHash = passwordHash;
            entity.PasswordSalt = passwordSalt;
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Reset mật khẩu thất bại.");

            PassWorldNew model = new PassWorldNew();
            model.User = entity;
            model.NewPass = newPass.ToString();
            return model;
        }

        public async Task<dynamic> ChangeProfile(User model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = _context.Users.Find(x => x.Id == model.Id).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            entity.FullName = model.FullName;
            entity.Avatar = model.Avatar;

            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Cập nhật thông tin thất bại.");

            return entity;
        }

        public async Task<dynamic> ChangePassword(UserVM model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            if (FormatterString.HasDiacritics(model.Password))
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Passworld không được có dấu hoặc khoảng cách.");

            var entity = _context.Users.Find(x => x.UserName == model.UserName).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            if (!string.IsNullOrEmpty(model.Password))
            {
                byte[] passHash, passSalt;
                passHash = entity.PasswordHash;
                passSalt = entity.PasswordSalt;
                var pass = PasswordExtensions.VerifyPasswordHash(model.Password, passHash, passSalt);
                if (pass != true)
                {
                    throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage("Mật khẩu không chính xác");
                }
                else
                {
                    if (model.newPass == model.confirmPass)
                    {
                        byte[] passwordHash, passwordSalt;
                        PasswordExtensions.CreatePasswordHash(model.newPass, out passwordHash, out passwordSalt);
                        entity.PasswordHash = passwordHash;
                        entity.PasswordSalt = passwordSalt;
                    }   
                }
            }
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Đổi mật khẩu thất bại.");

            return entity;
        }

        public async Task Delete(string id)
        {
            if (id == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");

            var entity = _context.Users.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            if(entity.Id == CurrentUser.Id)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Bạn không thể xóa tài khoản đang dùng");

            if(entity.UnitRoleCode == "ADMIN")
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Bạn không thể xóa tài khoản quản trị");

            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            entity.IsDeleted = true;
            //var filter = Builders<dynamic>.Filter.Where(x => x.Id == entity.IdCBCC);
            //var update = Builders<CanBoCongChucModel>.Update
            //    .Set(x=>x.UnitRole, null)
            //    .Set(x => x.IsSyncUser,false);
            await UserDeleted.CreateAsync(entity);
            var filterUser = Builders<User>.Filter.Where(x => x.Id == entity.Id);
            await _context.Users.DeleteOneAsync(filterUser);
            await _loggingService.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.DELETED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.DELETE_SUCCESS + " tài khoản " + entity.UserName)
                .WithBsonElementId(entity.IdCBCC != null ? entity.IdCBCC : entity.Id)
                .WithBsonElementValue(entity.ToJson()).SaveChanges();
        }

        public async Task DeleteByEmail(string email)
        {
            if (email == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");

            var entity = _context.Users.Find(x => x.Email == email && !x.IsDeleted).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            entity.IsDeleted = true;
            var result = await BaseMongoDang.DeleteAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
        }

        public async Task<User> FindUserWithUserName(string input)
        {
            var builder = Builders<User>.Filter;
            var filter = builder.Where(q => q.UserName.Equals(input));
            var query = _context.Users.Find(filter);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<dynamic> CreateUserByDonVi(IdFromBodyModel model)
        {
            var a = model.Id.Split("-");
            var listDonVi = await _context.DonVis.Find(x => !x.IsDeleted  &&  x.DonViCha == a[0]).ToListAsync();
            var list = new List<dynamic>();
            var listKH = new List<dynamic>();
            foreach (var item in listDonVi)
            {
                var str = item.Ten.Split(" ");
                var tenTruong = a[1].ToUpper() + " - " + item.Ten;
                var str1 = str[0];
                if (FormatterString.ConvertToEmail(str1) == "truong")
                {
                    var ten = "";
                    ten = item.Ten.Normalize().Replace("Trường", "");
                    ten = ten.Normalize().Replace("TRƯỜNG", "");
                    var tenUser = "";
                    tenUser = ten.Normalize().Replace("Mẫu giáo", "MG");
                    tenUser = tenUser.Normalize().Replace("MẪU GIÁO", "MG");
                    tenUser = tenUser.Normalize().Replace("Mầm non", "MN");
                    tenUser = tenUser.Normalize().Replace("Tiểu học", "TH");
                    tenUser = tenUser.Normalize().Replace("Trung học cơ sở", "THCS");
                    var userName = a[1] + "." + FormatterString.ConvertToEmail(tenUser);
                    int Resultfail = 0;
                    var checkName = _context.Users.Find(x => !x.IsDeleted && x.UserName == userName).FirstOrDefault();
                    if (checkName == null)
                    {
                        var user = new User
                        {
                            UserName = userName,
                            FullName = tenTruong,
                            CreatedAt = DateTime.Now,
                            CreatedBy = CurrentUserName,
                            IsVerified = false,
                            IsSyncPasswordSuccess = true,
                            IsActived = true,
                        };
                        var unitRole = _context.UnitRole.Find(x => !x.IsDeleted && x.Id == "63b63140fb2d6badb1907e2f").FirstOrDefault();
                        var unitRoleShort = new UnitRoleShort(unitRole);
                        user.DonVi = new DonViShort(item);
                        user.DonViIds = _donViService.GetListDonViId(item.Id);
                        user.UnitRoleId = unitRoleShort.Id;
                        user.IsOnlySeeMe = unitRoleShort.IsOnlySeeMe;
                        user.UnitRoleCode = unitRoleShort.Code;
                        user.LevelUnitRole = unitRoleShort.Level;
                        if (unitRoleShort.DonViIds != default)
                        {
                            if (user.DonViIdsByUnitRole == default)
                                user.DonViIdsByUnitRole = new List<string>();

                            user.DonViIdsByUnitRole.AddRange(unitRoleShort.DonViIds);
                        }
                        byte[] passwordHash, passwordSalt;
                        if (string.IsNullOrEmpty(user.Password))
                            user.Password = DefaultPassword.Password;

                        PasswordExtensions.CreatePasswordHash(user.Password, out passwordHash, out passwordSalt);
                        user.PasswordHash = passwordHash;
                        user.PasswordSalt = passwordSalt;
                        var result = await BaseMongoDang.CreateAsync(user);
                        if (result.Entity.Id == default || !result.Success)
                            list.Add(user);
                    }
                    else
                    {
                        list.Add(item.Ten);
                    }
                }
            }
            return list;
        }

        public async Task<bool> ChangeAvatar(string id, string userId)
        {
            if (userId != null)
            {
                var model = _collectionUser.Find(x => x.Id == userId).FirstOrDefault();
                if (model != null)
                {
                    var filter = Builders<User>.Filter.Where(x => x.Id == userId);
                    var update = Builders<User>.Update.Set(x => x.Avatar, id);
                    var result = _collectionUser.UpdateOneAsync(filter, update);
                    if (result.Result.MatchedCount == 0)
                        throw new ResponseMessageException()
                            .WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage(DefaultMessage.UPDATE_SUCCESS);
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public async Task<bool> ResetAvatar(string id)
        {
            if (id != null)
            {
                var model = _collectionUser.Find(x => x.Id == id).FirstOrDefault();
                if (model != null)
                {
                    var filter = Builders<User>.Filter.Where(x => x.Id == id);
                    var update = Builders<User>.Update.Set(x => x.Avatar, null);
                    var result = _collectionUser.UpdateOneAsync(filter, update);
                    var filterfile = Builders<File>.Filter.Where(x => x.Id == model.Avatar);
                    await _collectionFile.DeleteOneAsync(filterfile);
                    if (result.Result.MatchedCount == 0)
                        throw new ResponseMessageException()
                            .WithCode(EResultResponse.FAIL.ToString())
                            .WithMessage(DefaultMessage.DELETE_FAILURE);
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
    }
}
