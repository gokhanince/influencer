# Login Test - Swagger UI ile

## 🔍 Swagger UI'da Login Test Etme

### Adım 1: Swagger UI'ı Aç
1. Browser'da aç: **http://localhost:5000/swagger**
2. Tüm API endpoint'lerini göreceksin

### Adım 2: Login Endpoint'ini Bul
1. "auth" bölümünü aç
2. "POST /auth/login" endpoint'ini bul
3. "Try it out" butonuna tıkla

### Adım 3: Login Yap
1. Request body'ye şunu gir:
```json
{
  "email": "company@example.com",
  "password": "Company@123456"
}
```

2. "Execute" butonuna tıkla
3. Response'u kontrol et

### Beklenen Response (Başarılı)
```json
{
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Beklenen Response (Başarısız)
```json
{
  "message": "Invalid email or password"
}
```

---

## 🔧 Sorun Giderme

### Eğer "Database initialization error" alırsan:
- Bu normal, PostgreSQL yüklü değil
- API yine de çalışıyor
- Login endpoint'i test edebilirsin

### Eğer "Invalid email or password" alırsan:
- Şifre yanlış olabilir
- Email yanlış olabilir
- Kullanıcı seeded değilmiş olabilir

### Eğer "Connection refused" alırsan:
- Backend çalışmıyor
- Terminal'de `dotnet run` çalıştır

---

## ✅ Test Adımları

1. **Swagger UI'ı Aç**
   - http://localhost:5000/swagger

2. **Login Endpoint'ini Bul**
   - POST /auth/login

3. **Test Credentials Gir**
   - Email: company@example.com
   - Password: Company@123456

4. **Execute Et**
   - Response'u kontrol et

5. **Token Al**
   - Response'dan token'ı kopyala

6. **Diğer Endpoint'leri Test Et**
   - Token'ı Authorization header'ına ekle
   - Diğer endpoint'leri test et

---

## 🎯 Başarı Kriterleri

✅ **Login başarılı ise:**
- Response status: 200 OK
- Response body'de "token" var
- Token JWT formatında

❌ **Login başarısız ise:**
- Response status: 401 Unauthorized
- Response body'de "Invalid email or password"

---

## 📝 Test Hesapları

| Email | Şifre | Rol |
|-------|-------|-----|
| company@example.com | Company@123456 | Company |
| influencer@example.com | Influencer@123456 | Influencer |
| admin@platform.com | Admin@123456 | Admin |

---

## 🚀 Sonraki Adımlar

1. Login başarılı olursa:
   - Token'ı kopyala
   - Diğer endpoint'leri test et
   - Authorization header'ına token ekle

2. Login başarısız olursa:
   - Credentials'ı kontrol et
   - Backend'in çalışıp çalışmadığını kontrol et
   - Terminal'de hata mesajlarını kontrol et

---

**Swagger UI'da test etmeye başla!**
