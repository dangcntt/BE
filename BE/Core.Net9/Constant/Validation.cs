using System.Globalization;
using System.Text.RegularExpressions;
using DefaultRepository.Common;
using DefaultRepository.Constant;
using DefaultRepository.Models.BaseModels;
using MongoDB.Bson;

namespace Core.Net9.Constant
{
    public static class Validation
    {
        internal static bool  IsCccd_Cmnd(string pText)
        {
            if (pText == null)
                return false;
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            // CỦA ẤN ĐỘ LÀ Z5239707
            if (pText.Length < 8 || pText.Length > 12 )
            {
                return false;
            }
            return true;
        }

        internal static bool  Is_Number(string pText, int length)
        {
            if (pText == null)
                return false;
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            if (!regex.IsMatch(pText) || pText.Length != length)
            {
                return false;
            }
            return true;
        }

        internal static bool IsDateValid(DateTime? date)
        {
            DateTime result;
            if (date == null) return false;
            if (date?.ToLocalTime().Year < 1900)
            {
                return false; 
            }
           return  DateTime.TryParseExact(date?.ToLocalTime().ToString(FormatTime.FORMAT_DATE), FormatTime.FORMAT_DATE, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

        }

        internal static bool IsObject(dynamic model)
        {
            if (model == null) return false;
            string validObjId = "" + model.Id;
            if (model != null && (ObjectId.TryParse(validObjId, out _) && model.Id != null && !model.Id.Equals("") && model.Name != null && !model.Name.Equals("")))
            {
                return true;
            }
            return false;
        }

        internal static bool IsCommonVaild(CommonModelShort model)
        {
            if (model == null) return false ; 
            string validObjId = "" + model.Id;
            var f = ObjectId.TryParse(validObjId, out _);
            if (model != null && (ObjectId.TryParse(validObjId, out _) && model.Id != null && !model.Id.Equals("") && model.Name != null && !model.Name.Equals("") && model.Code != null && !model.Code.Equals("")))
            {
                return true;
            }              
            return false;
        }
    
        internal static bool IsListConmonValid(List<CommonModelShort> models)
        {
            if (models == null) return true;  
            foreach (var model in models)
            {
                string validObjId = "" + model.Id;
                if (model.Id == null || model.Id.Equals("") || !ObjectId.TryParse(validObjId, out _) ||
                    model.Name == null || model.Name.Equals("") ||
                    model.Code == null || model.Code.Equals(""))
                {
                    return false;
                }
            }
            return true; 
        }

        internal static bool IsFile(FileShort model)
        {
            string validObjId = "" + model.FileId;
            if (!ObjectId.TryParse(validObjId, out _) || model.FileId == null || model.FileId.Equals("") ||
                    model.FileName == null || model.FileName.Equals("") ||
                    model.Ext == null || model.Ext.Equals(""))
                return true;
            return false;
        }

        internal static bool IsListFile(List<FileShort> models)
        {
            foreach (var model in models)
            {
                string validObjId = "" + model.FileId;
                if (!ObjectId.TryParse(validObjId, out _) || model.FileId == null || model.FileId.Equals("") ||
                    model.FileName == null || model.FileName.Equals("") ||
                    model.Ext == null || model.Ext.Equals("")
                    )
                {
                    return true;
                }
            }
            return false;
        }
    }
}