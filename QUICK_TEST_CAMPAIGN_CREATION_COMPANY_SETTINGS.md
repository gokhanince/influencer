# Quick Test Guide - Campaign Creation & Company Settings

## System Status
- ✅ Backend: Running on http://localhost:5002
- ✅ Frontend: Running on http://localhost:4200
- ✅ Database: Connected (SQL Server LocalDB)

---

## Test Credentials

**Company Account:**
- Email: `company@example.com`
- Password: `Company@123456`

---

## Test 1: Campaign Creation

### Steps:
1. Open http://localhost:4200/login
2. Login with company credentials
3. Navigate to http://localhost:4200/company/create-campaign
4. Fill in the form:
   - **Kampanya Başlığı:** "Yaz Koleksiyonu Tanıtımı"
   - **Sektör:** "Moda"
   - **Hedef Şehir:** "İstanbul"
   - **Toplam Bütçe:** "50000"
   - **İçerik Türü:** "Instagram Gönderi"
   - **Minimum Takipçi:** "10000"
   - **Başlangıç Tarihi:** (Today's date)
   - **Bitiş Tarihi:** (30 days from today)
5. Click "Kampanya Oluştur"
6. **Expected Result:** 
   - ✅ Success message appears
   - ✅ Redirects to company dashboard
   - ✅ Campaign appears in campaigns list

### Error Testing:
- Try submitting with empty title → Should show error
- Try submitting with end date before start date → Should show error
- Try submitting with 0 budget → Should show error

---

## Test 2: Company Settings - Profile Tab

### Steps:
1. Navigate to http://localhost:4200/company/settings
2. Click "👤 Profil" tab
3. Update fields:
   - **Şirket Adı:** "Acme Fashion Inc."
   - **Marka Adı:** "Acme Brands"
   - **Sektör:** "Moda"
   - **Şehir:** "İstanbul"
   - **Açıklama:** "Türkiye'nin en iyi moda markası"
4. Click "Değişiklikleri Kaydet"
5. **Expected Result:**
   - ✅ Success message: "Profile updated successfully!"
   - ✅ Data persists on page refresh

---

## Test 3: Company Settings - Billing Tab

### Steps:
1. Click "📋 Faturalama" tab
2. Fill in:
   - **Şirket Türü:** "Limited Şirket"
   - **Vergi Dairesi:** "Beyoğlu Vergi Dairesi"
   - **Vergi Numarası:** "1234567890"
   - **E-Fatura Durumu:** Check the checkbox
   - **Faturalama Adresi:** "Beyoğlu, İstanbul"
3. Click "Değişiklikleri Kaydet"
4. **Expected Result:**
   - ✅ Success message appears
   - ✅ Data is saved

---

## Test 4: Company Settings - Notifications Tab

### Steps:
1. Click "🔔 Bildirimler" tab
2. Toggle notification preferences:
   - ✅ Kampanya onaylandı
   - ✅ Influencer başvurdu
   - ✅ İçerik gönderildi
   - ✅ Ödeme tamamlandı
   - ✅ İade işlendi
3. Select notification channel: "E-posta"
4. Click "Tercihleri Kaydet"
5. **Expected Result:**
   - ✅ Success message appears
   - ✅ Preferences are saved

---

## Test 5: Company Settings - Team Tab

### Steps:
1. Click "👥 Takım" tab
2. Click "+ Takım Üyesi Ekle"
3. Fill in:
   - **Email:** "ahmet@sirket.com"
   - **Role:** "Editör"
4. Click "Ekle"
5. **Expected Result:**
   - ✅ Team member appears in list
   - ✅ Can change role from dropdown
   - ✅ Can remove member with "Kaldır" button

---

## Test 6: Company Settings - Security Tab

### Steps:
1. Click "🔒 Güvenlik" tab
2. Fill in password form:
   - **Mevcut Şifre:** "Company@123456"
   - **Yeni Şifre:** "NewPassword@123456"
   - **Şifre Onayla:** "NewPassword@123456"
3. Click "Şifre Güncelle"
4. **Expected Result:**
   - ✅ Success message appears
   - ✅ Password is updated
   - ✅ Can login with new password

---

## API Testing (Optional - Using Postman/cURL)

### Create Campaign
```bash
curl -X POST http://localhost:5002/api/company/campaigns \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Test Campaign",
    "targetCity": "Istanbul",
    "sector": "Fashion",
    "totalBudget": 50000,
    "contentType": "Instagram Post",
    "startDate": "2026-02-01",
    "endDate": "2026-03-01",
    "minFollowers": 10000,
    "cityFilter": "Istanbul,Ankara",
    "mandatoryTags": ["fashion", "style"],
    "captionTemplate": "Check out our new collection!"
  }'
```

### Get Company Settings Profile
```bash
curl -X GET http://localhost:5002/api/company/settings/profile \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### Update Company Settings Profile
```bash
curl -X PUT http://localhost:5002/api/company/settings/profile \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Acme Fashion",
    "brandName": "Acme",
    "sector": "Fashion",
    "city": "Istanbul",
    "description": "Fashion company",
    "website": "https://acme.com",
    "instagram": "https://instagram.com/acme",
    "facebook": "https://facebook.com/acme",
    "linkedin": "https://linkedin.com/company/acme"
  }'
```

---

## Troubleshooting

### Campaign Creation Not Working
1. Check backend is running: `http://localhost:5002/api/health`
2. Check JWT token is valid
3. Check browser console for errors
4. Verify form validation passes

### Settings Not Saving
1. Check network tab in browser DevTools
2. Verify response status is 200
3. Check backend logs for errors
4. Verify user is authenticated

### Form Validation Errors
- All required fields marked with *
- Budget must be > 0
- End date must be after start date
- Minimum followers must be >= 0

---

## Success Indicators

✅ **Campaign Creation:**
- Form submits without errors
- Success message appears
- Redirects to dashboard
- Campaign appears in list

✅ **Company Settings:**
- All tabs load without errors
- Data saves successfully
- Success messages appear
- Data persists on refresh

✅ **Error Handling:**
- Validation errors display correctly
- Form doesn't submit on errors
- Error messages are in Turkish
- User can correct and resubmit

---

## Notes

- All text is in Turkish (Türkçe)
- Form validation is comprehensive
- Error messages are user-friendly
- Loading states prevent double-submission
- All endpoints require authentication
- Database changes are persisted

---

**Ready to Test!** 🚀

Start testing the campaign creation and company settings functionality.
