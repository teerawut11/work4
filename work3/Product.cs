using System;

namespace work3
{
    public class Product
    {
        // 1. Field แบบ Private (เพื่อใช้ทำ Encapsulation)
        private string _id;
        private decimal _price;

        // 2. Property สำหรับ ID (Read-only: มีแต่ get ไม่มี set)
        public string Id
        {
            get { return _id; }
        }

        public string Name { get; set; }

        // 3. Property สำหรับ Price (ตรวจสอบราคาห้ามติดลบ)
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0) _price = 0; // ถ้ากรอกติดลบ ให้เซตเป็น 0
                else _price = value;
            }
        }

        public int Stock { get; set; }

        // 4. Constructor (รับค่าเริ่มต้นตอนสร้าง Object)
        public Product(string id, string name, decimal price, int stock)
        {
            this._id = id; // กำหนดค่า ID ครั้งแรกครั้งเดียว
            this.Name = name;
            this.Price = price; // ใช้ Property Price เพื่อเช็คเงื่อนไขค่าลบ
            this.Stock = stock;
        }

        // ช่วยให้แสดงรายการใน ListBox หรือ DataGridView ได้ง่ายขึ้น
        public override string ToString()
        {
            return $"{Id} - {Name} | Price: {Price:C} | Stock: {Stock}";
        }
    }
}