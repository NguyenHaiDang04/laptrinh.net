using System;
using System.Data;
using System.Data.SqlClient;
using BaiTap668.Shared.DTO;
using BaiTap668.Shared.DAL;

namespace BaiTap668.Shared.BUS
{
    public sealed class CatalogBus : ICatalogService
    {
        private readonly CatalogDal dal;
        public CatalogDefinition Definition
        {
            get; private set;
        }
        public CatalogBus(Db db, CatalogDefinition def)
        {
            Definition = def;
            dal = new CatalogDal(db, def);
        }
        public DataTable Search(string keyword)
        {
            return dal.Search(keyword);
        }
        public void Save(object key, object[] values)
        {
            if (values.Length != Definition.Fields.Length)
                throw new ArgumentException("Thiếu thông tin.");
            for (int i = 0; i < values.Length; i++)
            {
                var f = Definition.Fields[i];
                if (f.Type == typeof(string))
                {
                    var value = Convert.ToString(values[i]).Trim();
                    if (f.Required && value.Length == 0)
                        throw new ArgumentException(f.Label + " không được để trống.");
                    if (value.Length > f.MaxLength)
                        throw new ArgumentException(f.Label + " tối đa " + f.MaxLength + " ký tự.");
                    values[i] = !f.Required && value.Length == 0 ? null : value;
                }
                else if (f.Type == typeof(decimal) && Convert.ToDecimal(values[i]) < 0)
                    throw new ArgumentException(f.Label + " không được âm.");
                else if (f.Type == typeof(int))
                {
                    decimal number = Convert.ToDecimal(values[i]);
                    if (number < 0 || number > int.MaxValue || decimal.Truncate(number) != number)
                        throw new ArgumentException(f.Label + " phải là số nguyên không âm.");
                    values[i] = (int)number;
                }
                else if (f.Type == typeof(DateTime))
                    values[i] = Convert.ToDateTime(values[i]);
            }
            try
            {
                dal.Save(key, values);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new ArgumentException("Dữ liệu đã tồn tại. Kiểm tra email hoặc số điện thoại bị trùng.", ex);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new ArgumentException("Mã tham chiếu không hợp lệ hoặc dữ liệu vi phạm ràng buộc.", ex);
            }
        }
        public void Delete(object key)
        {
            if (key == null)
                throw new ArgumentException("Chọn bản ghi cần xóa.");
            try
            {
                dal.Delete(key);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Không thể xóa: dữ liệu đang được sử dụng trong chứng từ.", ex);
            }
        }
    }
}

