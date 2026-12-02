using System;
using System.Data;
using System.Collections.Generic;
using BaiTap668.Shared.BUS;
using BaiTap668.Shared.DTO;
using Billiards.DAL;
using Billiards.DTO;

namespace Billiards.BUS
{
    public sealed class BilliardsBus
    {
        private readonly BilliardsDal dal = new BilliardsDal();
        public ICatalogService MenuEditor
        {
            get; private set;
        }

        public BilliardsBus()
        {
            MenuEditor = new ValidatedCatalog(dal.Database,
                new CatalogDefinition("Dịch vụ", "MenuDichVu", "MaDV", true,
                    new Field("TenDV", "Tên dịch vụ", typeof(string)),
                    new Field("DonGia", "Đơn giá", typeof(decimal)),
                    new Field("TonKho", "Tồn kho", typeof(int)),
                    new Field("QuanLyTon", "Trừ tồn kho", typeof(bool))),
                values =>
                {
                    decimal stock = Convert.ToDecimal(values[2]);
                    if (stock < 0 || stock > int.MaxValue || decimal.Truncate(stock) != stock)
                        throw new ArgumentException("Tồn kho phải là số nguyên không âm.");
                });
        }

        public DataTable Tables()
        {
            return dal.Tables();
        }
        public DataTable Menu()
        {
            return dal.Menu();
        }
        public DataTable Services(int table)
        {
            return dal.Services(table);
        }
        public DataTable Report()
        {
            return dal.Report();
        }
        public int Open(int table)
        {
            return dal.Open(table);
        }
        public SessionDto Preview(int table)
        {
            return dal.Preview(table);
        }
        public SessionDto Checkout(int table)
        {
            return dal.Checkout(table);
        }

        public void Save(int table, DataTable data)
        {
            if (data == null)
                throw new ArgumentException("Chọn bàn trước khi lưu.");
            var ids = new HashSet<int>();
            foreach (DataRow row in data.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                decimal quantity = Convert.ToDecimal(row["SoLuong"]);
                int serviceId = Convert.ToInt32(row["MaDV"]);
                if (serviceId <= 0 || !ids.Add(serviceId) || quantity <= 0
                    || quantity > int.MaxValue || decimal.Truncate(quantity) != quantity)
                    throw new ArgumentException("Dịch vụ không trùng, số lượng phải là số nguyên dương.");
            }
            dal.Save(table, data);
        }
    }
}
