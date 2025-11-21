using System;
using System.Collections.Generic;
using DefaultRepository.Common;
using DefaultRepository.NghiepVu;

namespace DefaultRepository.Params.BaseParam
{
    public class PagingParam
    {
        public int Start { get; set; } = 1;
        public int Limit { get; set; } = 10;
        public string SortBy { get; set; }
        public bool SortDesc { get; set; }
        public string Content { get; set; }

        public int Skip
        {
            get
            {
                return (Start > 0 ? Start - 1 : 0) * Limit;
            }
        }

    }


    public class CanBoCongChucPaging : PagingParam
    {
        public  string DonViId { get; set; }
         
        public  string UnitRoleId { get; set; }


        public bool IsChildren { get; set; } = false;

        public string TrangThaiHoSoId
        {
            get; set;
        }
        
    }

    public class UserPaging : PagingParam
    {
        public string DonViId { get; set; }

        public bool Status { get; set; } = true;

        public string? RoleId { get; set; }

    }





    public class LoggingPaging : PagingParam
    {
        public  string DonViId { get; set; }
        
        public  string FullName { get; set; }
        
        public string CollectionName { get; set; }
        
        public  string UserName { get; set; }
    }
    
    
    public class SyncResultPaging : PagingParam
    {
        public  string DonViId { get; set; }
        
        public  string FullName { get; set; }
        
        public  string Email { get; set; }
        
        public bool Status { get; set; } = false; 
        
        public DateTime? StartDate { get; set; }
        
        
        public DateTime? EndDate { get; set; }
        
        
    }
    
    
    
    public class CanBoCongChucSyncPaging : CanBoCongChucPaging
    {
        public bool isSync { get; set; } = false; 
    }
    
    
    public class TraCuuThongTinPaging : PagingParam
    {
        public  string HoVaTen{ get; set; }
        public  string SoCmnd { get; set; }
        public  DonViShort DonVi{ get; set; }
        public  PhongBanModelShort PhongBan{ get; set; }
        public  CommonModelShort ChucVu{ get; set; }
        public  CommonModelShort Ngach{ get; set; }
        public  CommonModelShort Bac{ get; set; }
        public  CommonModelShort LoaiBienChe{ get; set; }
        public  CommonModelShort DanToc{ get; set; }      
        public  CommonModelShort GioiTinh{ get; set; }
        public  CommonModelShort TonGiao{ get; set; }
        public  CommonModelShort TrinhDoVanHoa{ get; set; }
        public  CommonModelShort TiengAnh{ get; set; }
        public  CommonModelShort TinHoc{ get; set; }
        public  CommonModelShort TrinhDoDaoTao{ get; set; }      
        public  CommonModelShort LyLuanChinhTri{ get; set; }
        public  CommonModelShort QuanLyNhaNuoc{ get; set; }
        public  CommonModelShort TiêuChiKhac{ get; set; }
        public string Content { get; set;  }
    }
    
    




    public class PagingModel<T>
    {
        public long TotalRows { get; set; }

        // public long TotalRows { get; set; }
        public IEnumerable<T> Data { get; set; }
    }
    public class PagingParamDonVi
    {
        public int Start { get; set; } = 1;
        public int Limit { get; set; } = 10;
        public string SortBy { get; set; }
        public bool SortDesc { get; set; }
        public string Content { get; set; }
        public string DonViId { get; set; }
      

        public int Skip
        {
            get
            {
                return (Start > 0 ? Start - 1 : 0) * Limit;
            }
        }
    }


}