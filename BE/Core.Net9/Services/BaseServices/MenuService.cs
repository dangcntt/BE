using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.ViewModels;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;
using MongoDB.Bson;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Exceptions.EResultResponse;

namespace Core.Net9.Services.BaseServices
{
    public class MenuService : BaseService, IMenuService
    {
        private DataContext _context;
        private BaseMongoDang<Menu, string> BaseMongoDang;
        private BaseMongoDang<UnitRole, string> BaseMongoDTCUnitRole;
        private List<string> ListActionDefault = new List<string>() {"manage","read", "create", "update", "delete"};
        public MenuService(
            ILoggingService logger,
            DataContext context,
            IHttpContextAccessor contextAccessor) :
            base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<Menu, string>(_context.Menu);
            BaseMongoDTCUnitRole = new BaseMongoDang<UnitRole, string>(_context.UnitRole);
        }
        
        public async Task<dynamic> Create(Menu model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var checkName = _context.Menu.Find(x => !x.IsDeleted && (x.Resource == model.Resource || x.Name == model.Name)).FirstOrDefault();
            if (checkName != default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Tên menu hoặc tên hành động đã tồn tại trong hệ thống");
            var entity = new Menu
            {
                Id = BsonObjectId.GenerateNewId().ToString(),
                Name = model.Name,
                Path = model.Path,
                Icon = model.Icon,
                ParentId = model.ParentId,
                Level = model.Level,
                Sort = model.Sort,
                CreatedAt = DateTime.Now,
                CreatedBy = CurrentUserName,
                IsDeleted = false,
            };
            if (model.Name != null)
            {
                entity.Resource = ConvertToUnsign(model.Name.ToLower());
                entity = HandleAction(entity);
            }
            var result = await BaseMongoDang.CreateAsync(entity);
            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);
            return entity;
        }

        private dynamic HandleAction(Menu menu)
        {
            if (menu.ListAction == default)
            {
                menu.ListAction = new List<string>();
            }
            else
            {
                menu.ListAction.Clear();
            }
            foreach (var item in ListActionDefault)
            {
                var actionName = item + "-" + menu.Resource.ToUpper() + "-" + menu.Id;
                menu.ListAction.Add(actionName);
            }
            return menu;
        }

        public async Task<dynamic> Update(Menu model)
        {
            if (model == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Menu.Find(x => x.Id == model.Id).FirstOrDefault();
            var oldResource = entity.Resource; 
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            var checkName = _context.Menu.Find(x => x.Id != model.Id && x.Name == model.Name && x.IsDeleted != true).FirstOrDefault();
            if (checkName != default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.NAME_EXISTED);
            entity.Name = model.Name;
            entity.Path = model.Path;
            entity.Icon = model.Icon;
            entity.ParentId = model.ParentId;
            entity.Level = model.Level;
            entity.Sort = model.Sort;
            entity.ModifiedBy = CurrentUserName;
            entity.ModifiedAt = DateTime.Now;
            if (model.Name != null)
            {
                entity.Resource = ConvertToUnsign(model.Name.ToLower());
                entity = HandleAction(entity);
            }
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            
            var code  =  await  UpdateUnitRole(oldResource,entity.Resource,entity.Id);
            if (!code)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Cập nhật Unit Role thất bại");
            }
            return entity;
        }

        public async Task Delete(string id)
        {
            if (id == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            var entity = _context.Menu.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            
            entity.IsDeleted = true;
            entity.ModifiedBy = CurrentUserName;
            entity.ModifiedAt = DateTime.Now;
            var result = await BaseMongoDang.DeleteAsync(entity);
            
             if (!result.Success)
                 throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                     .WithMessage(DefaultMessage.DELETE_FAILURE);
            
            var code  =  await  DeleteUnitRole(entity.Resource,entity.Id);
            if (!code)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Cập nhật Unit Role thất bại");
            }
        }

        public async Task<dynamic> Get()
        {
            return await _context.Menu.Find(x => x.IsDeleted != true).ToListAsync();
        }
        
        public async Task<dynamic> GetAllVM()
        {
            var data = await _context.Menu.Find(x => x.IsDeleted != true).ToListAsync();
            List<MenuVM> list = new List<MenuVM>();
            foreach (var item in data)
            {
                MenuVM menu = new MenuVM(item);
                menu.ListActionShow = new List<customAction>();
                foreach (var i in item.ListAction)
                {
                    customAction itemDV = new customAction(i);
                    menu.ListActionShow.Add(itemDV);
                }
                list.Add(menu);
            }
            return list;
        }

        public async Task<dynamic> GetById(string id)
        {
            return await _context.Menu.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefaultAsync();
        }

        public async Task<PagingModel<Menu>> GetPaging(PagingParam param)
        {
            PagingModel<Menu> result = new PagingModel<Menu>();
            var builder = Builders<Menu>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => x.IsDeleted == false));
            if (!String.IsNullOrEmpty(param.Content))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.Name.Trim().ToLower().Contains(param.Content.Trim().ToLower())));
            }
            string sortBy = nameof(Menu.Name);
            result.TotalRows = await _context.Menu.CountDocumentsAsync(filter);
            result.Data = await _context.Menu.Find(filter)
                .Sort(param.SortDesc
                    ? Builders<Menu>
                        .Sort.Ascending(sortBy)
                    : Builders<Menu>
                        .Sort.Descending(sortBy))
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            return result;
        }

        public async Task<List<MenuTreeVM>> GetTree()
        {
            var listDonVi = await _context.Menu.Find(_ => _.IsDeleted != true).SortByDescending(donVi => donVi.Sort).ToListAsync();
            var parents = listDonVi.Where(x => x.ParentId == null).OrderByDescending(x=>x.Sort).ToList();
            List<MenuTreeVM> list = new List<MenuTreeVM>();
            foreach (var item in parents)
            {
                MenuTreeVM donVi = new MenuTreeVM(item);
                list.Add(donVi);
                GetLoopItem(ref list, listDonVi, donVi);
            }
            return list;
        }
        public async Task<List<MenuTreeVM>> GetTreeList()
        {
            var listDonVi = await _context.Menu.Find(_ => _.IsDeleted != true).SortByDescending(donVi => donVi.Sort).ToListAsync();
            var parents = listDonVi.Where(x => x.ParentId == null).OrderByDescending(x=>x.Sort).ToList();
            List<MenuTreeVM> list = new List<MenuTreeVM>();
            foreach (var item in parents)
            {
                MenuTreeVM donVi = new MenuTreeVM(item);
                list.Add(donVi);
                GetLoopItem(ref list, listDonVi, donVi);
            }
            return list;
        }
        private List<MenuTreeVM> GetLoopItem(ref List<MenuTreeVM> list, List<Menu> items, MenuTreeVM target)
        {
            
            var menu =  items.Where(x=>x.ParentId == target.Id).OrderByDescending(x=>x.Sort).ToList();
            if (menu.Count > 0)
            {
                target.Children = new List<MenuTreeVM>();
                foreach (var item in menu)
                {
                    MenuTreeVM itemDV = new MenuTreeVM(item);
                    target.Children.Add(itemDV);
                    // target.SubItems.Add(itemDV);
                    GetLoopItem(ref list, items, itemDV);
                }
            }
            return null;
        }
        
        public string ConvertToUnsign(string text)
        {
            string[] arr1 = new string[]
            {
                "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
                "đ",
                "é", "è", "ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ",
                "í", "ì", "ỉ", "ĩ", "ị",
                "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ", "ợ",
                "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ", "ự",
                "ý", "ỳ", "ỷ", "ỹ", "ỵ",".","\t"
            };
            string[] arr2 = new string[]
            {
                "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
                "d",
                "e", "e", "e", "e", "e", "e", "e", "e", "e", "e", "e",
                "i", "i", "i", "i", "i",
                "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
                "u", "u", "u", "u", "u", "u", "u", "u", "u", "u", "u",
                "y", "y", "y", "y", "y","",""
            };
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
            }
            return text.ToUpper().Replace(" ", "");
        }

        private async Task<dynamic> UpdateUnitRole(string actionOld , string actionNew , string id)
        {
            var unitRoles = _context.UnitRole.Find(x => x.ListMenu.Contains(actionOld)).ToList();
            foreach (var item in unitRoles)
            {
                var listAction = item.ListAction.FindAll(x => x.Contains(id));
                item.ListMenu.RemoveAll(x => x.Contains(actionOld));
                 item.ListAction.RemoveAll(x => x.Contains(id));
                 foreach (var action in listAction)
                {
                    var list = action.Split("-");
                    item.ListAction.Add(list[0] + "-" + actionNew + "-" + id);
                }
                 item.ListSubject.Where(x => x.subject == actionOld).ToList()
                    .ForEach(c => c.subject = actionNew);
                item.ListMenu.Add(actionNew);
                item.ModifiedAt = DateTime.Now;
                item.ModifiedBy = CurrentUserName;
                var result = await BaseMongoDTCUnitRole.UpdateAsync(item);
                if (!result.Success)
                    return false;
            }
            return true;
        }
    
        private async Task<dynamic> DeleteUnitRole(string action , string id)
        {
            var unitRoles = _context.UnitRole.Find(x => x.ListMenu.Contains(action)).ToList();
            foreach (var item in unitRoles)
            { ;
                item.ListMenu.RemoveAll(x => x.Contains(action));
                item.ListAction.RemoveAll(x => x.Contains(id));
                item.ListSubject.RemoveAll(x => x.subject == action);
                item.ModifiedAt = DateTime.Now;
                item.ModifiedBy = CurrentUserName;
                // var result = await BaseMongoDTCUnitRole.UpdateAsync(item);
                // if (!result.Success)
                //     return false;
            }
            return true;
        }

        public async Task<List<NavMenuVM>> GetTreeListMenuForCurrentUser(List<Menu> listMenu)
        {
            var parents = listMenu.Where(x => x.ParentId == null).OrderByDescending(x=>x.Sort).ToList();
            List<NavMenuVM> list = new List<NavMenuVM>();
            foreach (var item in parents) 
            {
                if (item != null && item.Id != null)
                {
                    NavMenuVM menu = new NavMenuVM(item);
                    list.Add(menu);
                    item.IsChecked = true;
                    UpdateMenu(listMenu, item);
                    GetLoopItemSubItems(ref list, listMenu, menu);  
                }
            }
            var remaining = listMenu.OrderByDescending(x=>x.Sort).Where(x => x.IsChecked == false).ToList();
            foreach (var item in remaining) 
            {
                if (item != null && item.Id != null)
                {
                    NavMenuVM menu = new NavMenuVM(item);
                    list.Add(menu);
                    item.IsChecked = true;
                    UpdateMenu(listMenu, item);
                    GetLoopItemSubItems(ref list, listMenu, menu);
                        
                }
            }
            return list;
        }

        public Task<dynamic> UpdateRoleMenu()
        {
            return null;
        }

        public async Task<List<Menu>> UpdateMenu(List<Menu> list , Menu menu )
        {
            int index = list.FindIndex(x => x.Id == menu.Id);
            list[index] = menu;
            return list;
        }

        private List<MenuTreeVM> GetLoopItemSubItems(ref List<NavMenuVM> listMenuVM, List<Menu> listMenu, NavMenuVM target)
        {
            var parents = listMenu.Where(x => x.ParentId == target.Id).OrderByDescending(x=>x.Sort).ToList();
            if (parents.Count == 0)
                return null;
            List<NavMenuVM> list = new List<NavMenuVM>();
            foreach (var item in parents)
            {
                if (target.Children == default)
                    target.Children = new List<NavMenuVM>();
                if (item != null && item.Id != null)
                {
                    NavMenuVM donVi = new NavMenuVM(item);
                    item.IsChecked = true;
                    UpdateMenu(listMenu, item);
                    target.Children.Add(donVi);
                    GetLoopItemSubItems(ref list, listMenu, donVi);  
                }
            }
            return null;
        }
        
        public async Task<List<MenuTreeVM>> GetTreeAll()
        {
            var listDonVi = await _context.Menu.Find(_ => _.IsDeleted != true).SortBy(donVi => donVi.Level).ToListAsync();
            var parents = listDonVi.ToList();
            List<MenuTreeVM> list = new List<MenuTreeVM>();
            foreach (var item in parents)
            {
                MenuTreeVM donVi = new MenuTreeVM(item);
                donVi.Children = new List<MenuTreeVM>();
                foreach (var i in item.ListAction)
                {
                    MenuTreeVM itemDV = new MenuTreeVM(i);
                    donVi.Children.Add(itemDV);
                }
                list.Add(donVi);
            }
            return list;
        }
    }
}