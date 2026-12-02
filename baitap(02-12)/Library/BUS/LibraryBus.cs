using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using BaiTap668.Shared.BUS;
using BaiTap668.Shared.DTO;
using Library.DAL;
using Library.DTO;

namespace Library.BUS
{
    public sealed class LibraryBus
    {
        private readonly LibraryDal dal = new LibraryDal();
        public ICatalogService BookEditor
        {
            get; private set;
        }
        public ICatalogService ReaderEditor
        {
            get; private set;
        }

        public LibraryBus()
        {
            BookEditor = new ValidatedCatalog(dal.Database,
                new CatalogDefinition("Đầu sách", "DauSach", "MaSach", true,
                    new Field("TenSach", "Tên sách", typeof(string), true, 200),
                    new Field("TheLoai", "Thể loại", typeof(string), true, 50),
                    new Field("SoLuongCon", "Số lượng còn", typeof(int))),
                values => CheckQuantity(values[2]));

            ReaderEditor = new ValidatedCatalog(dal.Database,
                new CatalogDefinition("Độc giả", "DocGia", "MaDocGia", true,
                    new Field("HoTen", "Họ tên", typeof(string)),
                    new Field("Email", "Email", typeof(string)),
                    new Field("NgayHetHanThe", "Hạn thẻ", typeof(DateTime))),
                CheckReader);
        }

        private static void CheckQuantity(object value)
        {
            decimal quantity = Convert.ToDecimal(value);
            if (quantity < 0 || quantity > int.MaxValue || decimal.Truncate(quantity) != quantity)
                throw new ArgumentException("Số sách phải là số nguyên không âm.");
        }

        private static void CheckReader(object[] values)
        {
            string email = Convert.ToString(values[1]).Trim();
            try
            {
                if (new MailAddress(email).Address != email)
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new ArgumentException("Email độc giả không hợp lệ.");
            }

            DateTime expiry;
            if (values[2] is DateTime)
                expiry = (DateTime)values[2];
            else if (!DateTime.TryParseExact(Convert.ToString(values[2]), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out expiry))
                throw new ArgumentException("Ngày hết hạn thẻ không hợp lệ.");
            if (expiry.Year < 1753)
                throw new ArgumentException("Ngày hết hạn thẻ không hợp lệ.");
            values[2] = expiry;
        }

        public DataTable Readers()
        {
            return dal.Readers();
        }
        public DataTable Books()
        {
            return dal.Books();
        }
        public DataTable Loans(int reader, string state)
        {
            return dal.Loans(reader, state);
        }
        public DataTable Overdue()
        {
            return dal.Overdue();
        }
        public DataTable Statistics()
        {
            return dal.Statistics();
        }

        public int Borrow(LoanDto dto)
        {
            if (dto == null || dto.MaDocGia <= 0 || dto.Lines == null || dto.Lines.Count == 0
                || dto.Lines.Any(line => line == null || line.MaSach <= 0 || line.SoLuong <= 0))
                throw new ArgumentException("Chọn độc giả và sách với số lượng dương.");
            if (dto.Lines.Select(line => line.MaSach).Distinct().Count() != dto.Lines.Count)
                throw new ArgumentException("Gộp các dòng trùng đầu sách.");
            return dal.Borrow(dto);
        }

        public void Return(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Chọn phiếu cần trả.");
            dal.Return(id);
        }
    }
}
