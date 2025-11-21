using System;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Core.Net9.Converters // Bạn có thể đổi namespace này tùy ý
{
    public class TimeConvertExtension : DateTimeConverterBase
    {
        // Danh sách các định dạng ngày tháng được chấp nhận
        private readonly string[] _formats =
        {
            "dd/MM/yyyy",
            "dd-MM-yyyy",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "dd/MM/yyyy HH:mm:ss", // Hỗ trợ thêm có giờ phút
            "yyyy-MM-ddTHH:mm:ss"  // Định dạng ISO
        };

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.Value == null)
            {
                return null;
            }

            var dateString = reader.Value.ToString();

            // Bỏ qua giá trị ngày tháng mặc định vô nghĩa
            if (string.IsNullOrWhiteSpace(dateString) || dateString == "01/01/0001 12:00:00 AM")
            {
                return null;
            }

            // 1. Thử parse chính xác theo danh sách định dạng
            if (DateTime.TryParseExact(dateString, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            // 2. Trường hợp chuỗi có chứa giờ nhưng định dạng lạ, thử cắt lấy phần ngày đầu tiên
            // Ví dụ: "20/11/2025 7:00 AM" -> Lấy "20/11/2025"
            var datePart = dateString.Split(' ')[0];
            if (DateTime.TryParseExact(datePart, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateOnly))
            {
                return dateOnly;
            }

            // Nếu không parse được thì trả về null (hoặc existingValue) thay vì ném lỗi
            return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                // Chuyển về LocalTime và format chuẩn yyyy-MM-dd để trả về client
                writer.WriteValue(dateTime.ToLocalTime().ToString("yyyy-MM-dd"));
            }
            else
            {
                writer.WriteNull();
            }
        }
    }
}