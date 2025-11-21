using System.Collections.Generic;
using DefaultRepository.NghiepVu;
using DefaultRepository.Params.BaseParam;

namespace DefaultRepository.FromBodyModels
{
    public class IdFromBodyModel
    {
        public string Id { get; set; }
    }


    public class IdLockAccountFromBodyModel : IdFromBodyModel
    {
        public bool IsLock { get; set; }
    }




    public class DonViFromBodyModel : IdFromBodyModel
    {
        public List<DonViShort> list { get; set; }
    }

    public class CodeFromBodyModel
    {
        public int Code { get; set; }

        public string DonViId { get; set; }

        public bool IsChildren { get; set; } = false;

        public string TrangThaiHoSoId
        {
            get; set;
        }
    }
    public class CodeFromBodyModelShort
    {
        public int Code { get; set; }

        public string IdCBCC { get; set; }
    }

    public class CanBoCongChucPaging1 : PagingParam
    {
        public string DonViId { get; set; }

        public string UnitRoleId { get; set; }


        public bool IsChildren { get; set; } = false;

        public string TrangThaiHoSoId
        {
            get; set;
        }

    }
    public class XuatExcelParam
    {
        public int Code { get; set; }
        public string DonViId { get; set; }
        public bool IsChildren { get; set; }
        public string TrangThaiHoSoId { get; set; }
        public string Content { get; set; }
        public int Skip
        {
            get
            {
                return (Start > 0 ? Start - 1 : 0) * Limit;
            }
        }
        public int Start { get; set; } = 1;
        public int Limit { get; set; } = 10;

    }
}