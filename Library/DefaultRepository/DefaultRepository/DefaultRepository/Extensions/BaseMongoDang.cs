using System;
using System.Threading.Tasks;
using DefaultRepository.Models.BaseModels;
using MongoDB.Driver;

namespace DefaultRepository.Extensions
{
    public class BaseMongoDang<T, TUEntity> where T : class, TEntity<TUEntity>
    {
        private readonly IMongoCollection<T> _collection;

        public BaseMongoDang(IMongoCollection<T> collection)
        {
            _collection = collection;
        }

        // 1. Tạo mới
        public async Task<ResultBaseMongo<T>> CreateAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
            if (entity.Id == null)
            {
                return new ResultBaseMongo<T>(entity, success: false);
            }
            return new ResultBaseMongo<T>(entity, success: true);
        }

        // 2. Cập nhật thông thường
        public async Task<ResultBaseMongo<T>> UpdateAsync(T entity)
        {
            var filter = Builders<T>.Filter.Eq(x => x.Id, entity.Id);
            var result = await _collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = true });

            bool isSuccess = result.IsAcknowledged && (result.MatchedCount > 0 || result.UpsertedId != null);
            return new ResultBaseMongo<T>(entity, isSuccess);
        }

        // ============================================================
        // PHẦN TÁCH BIỆT XÓA MỀM VÀ XÓA CỨNG
        // ============================================================

        /// <summary>
        /// XÓA MỀM (SOFT DELETE):
        /// Hàm này thực chất là Update/Ghi đè.
        /// Dùng để ẩn dữ liệu (ví dụ: set IsDeleted = true).
        /// Lưu ý: Trước khi gọi hàm này, bạn phải set thuộc tính IsDeleted = true cho entity.
        /// </summary>
        public async Task<ResultBaseMongo<T>> DeleteAsync(T entity)
        {
            // Sử dụng ReplaceOneAsync để ghi đè trạng thái mới (đã bị ẩn) vào DB
            var filter = Builders<T>.Filter.Eq(x => x.Id, entity.Id);
            var result = await _collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = false }); 
            // Upsert=false vì xóa thì data phải có sẵn

            bool isSuccess = result.IsAcknowledged && result.MatchedCount > 0;
            return new ResultBaseMongo<T>(entity, isSuccess);
        }

        /// <summary>
        /// XÓA CỨNG (HARD DELETE):
        /// Hàm này xóa vĩnh viễn dữ liệu khỏi Database.
        /// Dùng khi xóa nhầm hoặc muốn dọn sạch rác.
        /// </summary>
        public async Task<ResultBaseMongo<T>> HardDeleteAsync(T entity)
        {
            var filter = Builders<T>.Filter.Eq(p => p.Id, entity.Id);

            // Dùng DeleteOneAsync để xóa thật
            var deleteResult = await _collection.DeleteOneAsync(filter);

            bool isSuccess = deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;

            // Trả về entity để biết cái gì vừa bị xóa (tùy nhu cầu)
            return new ResultBaseMongo<T>(entity, isSuccess);
        }

        // Xóa cứng theo ID (Đã sửa lỗi chính tả DeleteByIdsync -> DeleteByIdAsync)
        // Xóa mềm theo ID (Soft Delete by ID)
        public async Task<ResultBaseMongo<T>> DeleteByIdAsync(TUEntity id)
        {
            // 1. Tạo bộ lọc tìm kiếm theo ID
            var filter = Builders<T>.Filter.Eq(p => p.Id, id);

            // 2. Tạo định nghĩa cập nhật (Chỉ sửa trường IsDeleted và DeletedDate)
            // Lưu ý: "IsDeleted" và "DeletedDate" phải khớp tên với tên trường trong MongoDB hoặc Model của bạn
            var update = Builders<T>.Update
                .Set("IsDeleted", true)
                .Set("ModifiedAt", DateTime.UtcNow); // Nên dùng UtcNow để đồng bộ thời gian

            // 3. Gọi lệnh UpdateOneAsync (Cập nhật 1 bản ghi)
            var updateResult = await _collection.UpdateOneAsync(filter, update);

            // 4. Kiểm tra: Thành công nếu có ít nhất 1 dòng bị thay đổi (ModifiedCount > 0)
            bool isSuccess = updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;

            // Trả về kết quả (Entity là default/null vì mình không load nó lên)
            return new ResultBaseMongo<T>(default, isSuccess);
        }
    }

    // Class kết quả trả về (Giữ nguyên)
    public class ResultBaseMongo<T>
    {
        public ResultBaseMongo() { }

        public ResultBaseMongo(bool success)
        {
            Success = success;
        }

        public ResultBaseMongo(T entity, bool success = false)
        {
            Entity = entity;
            Success = success;
        }

        public T Entity { get; set; }
        public bool Success { get; set; }
    }
}