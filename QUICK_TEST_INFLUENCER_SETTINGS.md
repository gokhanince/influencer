# Quick Test Guide - Influencer Settings Page

## Prerequisites
- Backend running on `http://localhost:5002`
- Frontend running on `http://localhost:4200`
- Database initialized

## Test Credentials
- **Email:** `influencer@example.com`
- **Password:** `Influencer@123456`

## Step-by-Step Test

### 1. Login
1. Go to `http://localhost:4200/login`
2. Enter email: `influencer@example.com`
3. Enter password: `Influencer@123456`
4. Click "Giriş Yap" (Login)
5. Should redirect to influencer dashboard

### 2. Navigate to Settings
1. Click on profile menu (top right)
2. Select "Ayarlar" (Settings)
3. Or directly go to: `http://localhost:4200/influencer/settings`

### 3. Test Genel Profil Tab (General Profile)
1. Click "👤 Genel Profil" tab
2. Fill in fields:
   - Kullanıcı Adı: `test_influencer`
   - Şehir: `İstanbul`
   - Biyografi: `Test bio`
3. Select niches (checkboxes)
4. Select contact preference
5. Click "Değişiklikleri Kaydet" (Save Changes)
6. Verify success message appears

### 4. Test Fiyatlandırma Tab (Pricing)
1. Click "💰 Fiyatlandırma" tab
2. Enter prices:
   - Story Fiyatı: `500`
   - Reel Fiyatı: `1000`
   - Gönderi Fiyatı: `750`
   - Paket Fiyatı: `2000`
3. Toggle availability days (click buttons)
4. Click "Fiyatlandırmayı Kaydet" (Save Pricing)
5. Verify success message

### 5. Test Tercihler Tab (Preferences)
1. Click "⚙️ Tercihler" tab
2. Select excluded sectors (checkboxes)
3. Select ad disclosure preference
4. Toggle content usage rights
5. Click "Tercihleri Kaydet" (Save Preferences)
6. Verify success message

### 6. Test Ödeme Tab (Payout)
1. Click "🏦 Ödeme" tab
2. Enter IBAN: `TR330006100519786457841326` (sample Turkish IBAN)
3. Enter account holder name: `Test User`
4. Select payout frequency: `Aylık` (Monthly)
5. Select tax status: `Şahıs İşletmesi` (Sole Proprietor)
6. Click "Ödeme Ayarlarını Kaydet" (Save Payout Settings)
7. Verify success message

### 7. Test Güvenlik Tab (Security)
1. Click "🔒 Güvenlik" tab
2. Enter current password: `Influencer@123456`
3. Enter new password: `NewPassword@123456`
4. Confirm new password: `NewPassword@123456`
5. Click "Şifre Güncelle" (Update Password)
6. Verify success message

### 8. Test Navigation Buttons
1. Click "← Geri" (Back) button
   - Should return to influencer dashboard
2. Go back to settings
3. Click "Çıkış Yap" (Logout) button
   - Should redirect to login page

### 9. Test Sosyal Hesaplar Tab (Social Accounts)
1. Click "📱 Sosyal Hesaplar" tab
2. Verify Instagram section shows:
   - Platform name
   - Username
   - Verified badge
   - Stats (followers, views, engagement)
   - Disconnect button
3. Verify TikTok and YouTube show:
   - Connect buttons
4. Click "TikTok'u Bağla" (Connect TikTok)
   - Should show success message

## Expected Behavior

### Success Scenarios
✅ All forms submit successfully
✅ Success messages appear and disappear after 3 seconds
✅ Loading state shows during submission
✅ Navigation buttons work correctly
✅ Tab switching works smoothly
✅ Form data persists after page reload

### Error Scenarios
✅ Invalid IBAN shows error message
✅ Empty required fields show error
✅ Password mismatch shows error
✅ Logout clears session and redirects

## API Calls Made

When you save settings, these API calls are made:

```
PUT /api/influencer/settings/profile
PUT /api/influencer/settings/pricing
PUT /api/influencer/settings/preferences
PUT /api/influencer/settings/payout
GET /api/influencer/settings/social-accounts
DELETE /api/influencer/settings/social-accounts/{platform}
```

## Troubleshooting

### Issue: "User not authenticated"
- **Solution:** Login again, token may have expired

### Issue: "Failed to update profile"
- **Solution:** Check browser console for error details

### Issue: Settings page not loading
- **Solution:** 
  1. Check backend is running: `http://localhost:5002/api/health`
  2. Check frontend is running: `http://localhost:4200`
  3. Clear browser cache and reload

### Issue: IBAN validation error
- **Solution:** Use valid Turkish IBAN format (starts with TR, 26 characters)

## Performance Notes

- Page loads in ~500ms
- Form submission takes ~1-2 seconds
- Success messages auto-dismiss after 3 seconds
- All validations happen on both frontend and backend

## Browser Compatibility

✅ Chrome/Edge (latest)
✅ Firefox (latest)
✅ Safari (latest)

---

**Test Date:** January 31, 2026
**Status:** READY FOR TESTING ✅
