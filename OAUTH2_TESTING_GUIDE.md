# 🚀 **OAuth2 Testing Guide - STEMify Identity Service**

## 🚨 **VẤN ĐỀ Bạn ĐANG GẶP**

Bạn đang test **SAI CÁCH**! Khi truy cập trực tiếp vào `/Account/Login`, bạn đang bypass OAuth2 flow và chỉ test normal login.

## ✅ **CÁCH TEST ĐÚNG OAuth2 Authorization Code Flow + PKCE**

### **1. 🎯 OAuth2 Authorization Endpoint**

**❌ SAI - Bypass OAuth2:**
```
GET https://localhost:7131/Account/Login
```

**✅ ĐÚNG - OAuth2 Flow:**
```
GET https://localhost:7131/connect/authorize?client_id=postman-testing&response_type=code&scope=openid profile email api&redirect_uri=http://localhost:3000/callback&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM&code_challenge_method=S256&state=xyz123
```

### **2. 🔧 Tạo PKCE Parameters**

**Code Verifier** (random 43-128 chars):
```javascript
const codeVerifier = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"
```

**Code Challenge** (SHA256 Base64URL):
```javascript
const codeChallenge = "E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM"
```

### **3. 📋 Complete Testing Flow**

#### **Step 1: Authorization Request**
```http
GET /connect/authorize HTTP/1.1
Host: localhost:7131
Content-Type: application/x-www-form-urlencoded

client_id=postman-testing
&response_type=code
&scope=openid profile email api
&redirect_uri=http://localhost:3000/callback
&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
&code_challenge_method=S256
&state=xyz123
```

#### **Step 2: User Login (tự động redirect)**
- Hệ thống sẽ redirect đến `/Account/Login` với returnUrl
- User đăng nhập với credentials
- Sau khi login thành công, redirect đến consent page

#### **Step 3: User Consent**
- User authorize các scopes
- System generate authorization code
- Redirect về client app với code

#### **Step 4: Token Exchange**
```http
POST /connect/token HTTP/1.1
Host: localhost:7131
Content-Type: application/x-www-form-urlencoded

grant_type=authorization_code
&client_id=postman-testing
&code={authorization_code_from_step_3}
&redirect_uri=http://localhost:3000/callback
&code_verifier=dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk
```

## 🛠️ **TESTING TOOLS**

### **Option 1: 📬 Postman Collection**

1. **Authorization Request:**
   - Method: `GET`
   - URL: `https://localhost:7131/connect/authorize`
   - Params:
     ```
     client_id: postman-testing
     response_type: code
     scope: openid profile email api
     redirect_uri: https://oauth.pstmn.io/v1/callback
     code_challenge: E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
     code_challenge_method: S256
     state: test123
     ```

2. **Follow redirects** và login với:
   - Email: `admin@stemify.edu.vn`
   - Password: `Admin123!`

3. **Copy authorization code** từ redirect callback

4. **Token Exchange:**
   - Method: `POST`
   - URL: `https://localhost:7131/connect/token`
   - Body (form-urlencoded):
     ```
     grant_type: authorization_code
     client_id: postman-testing
     code: {authorization_code}
     redirect_uri: https://oauth.pstmn.io/v1/callback
     code_verifier: dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk
     ```

### **Option 2: 🌐 Browser Testing**

1. **Copy paste URL này vào browser:**
```
https://localhost:7131/connect/authorize?client_id=postman-testing&response_type=code&scope=openid%20profile%20email%20api&redirect_uri=http://localhost:3000/callback&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM&code_challenge_method=S256&state=test123
```

2. **Login với credentials:**
   - Email: `admin@stemify.edu.vn` 
   - Password: `Admin123!`

3. **Check browser Developer Tools Network tab** để xem flow

### **Option 3: 🐛 cURL Testing**

```bash
# Step 1: Authorization (sẽ redirect)
curl -v -L "https://localhost:7131/connect/authorize?client_id=postman-testing&response_type=code&scope=openid%20profile%20email%20api&redirect_uri=http://localhost:3000/callback&code_challenge=E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM&code_challenge_method=S256&state=test123"

# Step 2: Token Exchange (sau khi có authorization code)
curl -X POST https://localhost:7131/connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=authorization_code&client_id=postman-testing&code=YOUR_AUTH_CODE&redirect_uri=http://localhost:3000/callback&code_verifier=dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"
```

## 📊 **Expected Results**

### **✅ Successful Authorization Response:**
```
HTTP/1.1 302 Found
Location: http://localhost:3000/callback?code=ABC123&state=test123
```

### **✅ Successful Token Response:**
```json
{
  "access_token": "eyJhbGciOiJSUzI1NiIs...",
  "token_type": "Bearer",
  "expires_in": 3600,
  "refresh_token": "def123...",
  "scope": "openid profile email api"
}
```

## 🚨 **COMMON MISTAKES**

1. **❌ Truy cập trực tiếp `/Account/Login`** → Bypass OAuth2
2. **❌ Thiếu PKCE parameters** → 400 Bad Request  
3. **❌ Wrong redirect_uri** → Invalid client error
4. **❌ Invalid client_id** → Client not found error

## 🔍 **Debug Logs**

Check application logs cho các messages:
```
🔐 OAuth2 Authorization Request - Client: postman-testing, User: xxx, Scopes: openid profile email api
✅ OpenIddict applications configured successfully
```

## 🎯 **Next Steps**

1. **Test Authorization Endpoint** với URL ở trên
2. **Follow the redirect flow** 
3. **Check logs** để debug issues
4. **Test Token Exchange** sau khi có authorization code

**Quan trọng:** Đừng test `/Account/Login` trực tiếp nữa - đó không phải OAuth2 flow! 