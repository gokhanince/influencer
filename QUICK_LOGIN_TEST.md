# ⚡ Hızlı Login Test

## 🎯 Swagger UI ile Test Et

### Adım 1: Swagger'ı Aç
```
http://localhost:5000/swagger
```

### Adım 2: Login Endpoint'ini Bul
- "auth" bölümünü aç
- "POST /auth/login" bul
- "Try it out" tıkla

### Adım 3: Test Credentials Gir
```json
{
  "email": "company@example.com",
  "password": "Company@123456"
}
```

### Adım 4: Execute Et
- "Execute" butonuna tıkla
- Response'u kontrol et

---

## ✅ Başarılı Response
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

## ❌ Başarısız Response
```json
{
  "success": false,
  "message": "Invalid email or password"
}
```

---

## 🔧 Sorun Giderme

### Backend çalışmıyor?
```bash
cd backend
dotnet run
```

### Frontend çalışmıyor?
```bash
cd frontend
npm start
```

### Database hatası normal mi?
✅ Evet, PostgreSQL yüklü değil ama API çalışıyor

---

## 📝 Test Hesapları

```
Email: company@example.com
Şifre: Company@123456

Email: influencer@example.com
Şifre: Influencer@123456

Email: admin@platform.com
Şifre: Admin@123456
```

---

**Swagger'da test etmeye başla!**
