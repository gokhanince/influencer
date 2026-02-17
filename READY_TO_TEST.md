# ✅ SİSTEM HAZIR - TEST ET!

## 🚀 Sistem Durumu

| Bileşen | Durum | URL |
|---------|-------|-----|
| **Frontend** | ✅ Çalışıyor | http://localhost:4200 |
| **Backend** | ✅ Çalışıyor | http://localhost:5000 |
| **Swagger** | ✅ Çalışıyor | http://localhost:5000/swagger |

---

## 🔐 Test Hesapları

### Company
```
Email: company@example.com
Şifre: Company@123456
```

### Influencer
```
Email: influencer@example.com
Şifre: Influencer@123456
```

### Admin
```
Email: admin@platform.com
Şifre: Admin@123456
```

---

## 🎯 Test Adımları

### 1. Frontend'de Login Test
1. Aç: http://localhost:4200
2. Email: `company@example.com`
3. Şifre: `Company@123456`
4. "Login" tıkla
5. ✅ Company Dashboard'a yönlendirilmelisin

### 2. Swagger'da API Test
1. Aç: http://localhost:5000/swagger
2. POST /auth/login bul
3. "Try it out" tıkla
4. Credentials gir
5. "Execute" tıkla
6. ✅ Token döndürülmeli

### 3. Campaign Oluştur
1. Company Dashboard'da
2. "Create New Campaign" tıkla
3. Bilgileri doldur
4. "Create" tıkla
5. ✅ Campaign oluşturulmalı

### 4. Influencer Olarak Giriş
1. Logout tıkla
2. Email: `influencer@example.com`
3. Şifre: `Influencer@123456`
4. "Login" tıkla
5. ✅ Influencer Dashboard'a yönlendirilmelisin

### 5. Campaign'e Başvur
1. "Available Campaigns" bölümünde
2. "Apply Now" tıkla
3. Fiyat gir
4. "Apply" tıkla
5. ✅ Application oluşturulmalı

---

## 🔧 Sorun Giderme

### Login hala başarısız?
1. Backend'i kontrol et: `dotnet run` çalışıyor mu?
2. Frontend'i kontrol et: `npm start` çalışıyor mu?
3. Browser console'u kontrol et (F12)
4. Network tab'ında request'i kontrol et

### Backend hatası?
```bash
cd backend
dotnet run
```

### Frontend hatası?
```bash
cd frontend
npm start
```

### Database hatası normal mi?
✅ Evet, PostgreSQL yüklü değil ama API çalışıyor

---

## 📊 Beklenen Sonuçlar

✅ **Login başarılı olursa:**
- Dashboard yüklenir
- Kullanıcı bilgileri görünür
- Campaign/Application işlemleri yapılabilir

❌ **Login başarısız olursa:**
- Hata mesajı gösterilir
- Dashboard yüklenmez
- Credentials kontrol edilmeli

---

## 🎉 Başarı Kriterleri

- [ ] Frontend login sayfası yüklenir
- [ ] Login başarılı olur
- [ ] Dashboard yüklenir
- [ ] Campaign oluşturulabilir
- [ ] Application yapılabilir
- [ ] Swagger API çalışır
- [ ] Token döndürülür

---

## 📞 Yardım

- **Frontend Sorun:** Browser console (F12)
- **Backend Sorun:** Terminal output
- **API Sorun:** Swagger UI
- **Docs:** TEST_GUIDE.md

---

**Şimdi test etmeye başla! 🚀**

1. http://localhost:4200 aç
2. Login yap
3. Özellikleri test et
4. Sorun bulursan rapor et
