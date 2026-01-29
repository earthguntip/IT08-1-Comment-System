# IT08-01

โปรเจกต์นี้เป็นระบบแสดงความคิดเห็น (Comment System)  
ผู้ใช้งานสามารถ:
- พิมพ์ comment และกด Enter เพื่อส่งข้อความ
- ชื่อผู้ comment จะเป็น Blend 285

---

## ภาพรวมระบบ

- Frontend แสดง UI สำหรับแสดงความคิดเห็น
- Backend Service REST API สำหรับดึงและบันทึก comment
- ใช้ฐานข้อมูล SQLite เพื่อความง่ายในการติดตั้งและทดสอบ

---

## Tech stack

### Backend
- C# .NET 8 (ASP.NET Core Web API)
- Entity Framework Core
- SQLite Database

### Frontend
- Angular 21
- TypeScript
- HTML / CSS

---

## Project structure

-COmmentApi // Backend
-Comment-Ui // Frontend
-README.md (คำอธิบาย)

## สิ่งที่ต้องติดตั้งก่อน

กรุณาติดตั้งโปรแกรมต่อไปนี้ก่อนรันระบบ:
- .NET SDK เวอร์ชัน 8.0
- Node.js เวอร์ชัน 18 
- Angular CLI  

## วิธีการ run project

1. Run Backend
cd CommentApi
dotnet restore
dotnet ef database update
dotnet run

เมื่อรันสำเร็จ Backend จะทำงานที่:
https://localhost:5193

Swagger สำหรับทดสอบ API
https://localhost:5193/swagger

2. Run frontend
เปิด terminal ใหม่ แล้วรัน:
cd comment-ui
npm install
ng serve

เปิดเว็บที่:
http://localhost:4200

**ใช้ SQLite ทำให้ไม่ต้องติดตั้ง Database เพิ่ม

## API ที่ใช้งาน
ดึง comment ตามหน้า
GET /api/comments/{pageCode}

ตัวอย่าง 
GET /api/comments/IT08-1

เพิ่ม comment ใหม่
POST /api/comments

ตัวอย่าง JSON:
{
  "pageCode": "IT08-1",
  "userName": "Blend 285",
  "message": "ขอได้ทำงานที่ 4h4p !!!"
}

Developer
ชื่อ: Watcharaphorn Guntip (Earth)