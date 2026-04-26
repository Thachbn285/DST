# 🔐 Auth Service API Documentation

## 📋 Tổng Quan

Auth Service cung cấp các API xác thực (Authentication) và phân quyền (Authorization) với JWT tokens.

- **Base URL**: `https://localhost:7000/api`
- **Version**: `v1`
- **Authentication**: Bearer Token (JWT)

---

## 📊 Danh Sách Tất Cả Các API

### 1️⃣ **Authentication Endpoints** (`/api/auth`)

#### 🔓 POST `/auth/login`
**Đăng nhập người dùng**

- **Method**: `POST`
- **Auth**: ❌ Không cần
- **Body**:
```json
{
  "username": "admin",
  "password": "admin123"
}
```

- **Response** (200 OK):
```json
{
  "success": true,
  "message": "Login successful",
  "token": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "base64refreshtoken...",
    "expiresAt": "2026-04-23T12:45:00Z",
    "expiresIn": 900,
    "tokenType": "Bearer"
  },
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@example.com",
    "role": "Admin",
    "createdAt": "2026-04-23T10:00:00Z"
  }
}
```

- **Error** (400 Bad Request):
```json
{
  "success": false,
  "message": "Invalid username or password"
}
```

- **Tài khoản mẫu**:
  - Username: `admin`, Password: `admin123` (Admin)
  - Username: `user`, Password: `user123` (User)

---

#### 🔓 POST `/auth/register`
**Đăng ký người dùng mới**

- **Method**: `POST`
- **Auth**: ❌ Không cần
- **Body**:
```json
{
  "username": "newuser",
  "password": "password123"
}
```

- **Query Parameters**:
  - `email`: Email của người dùng (bắt buộc)

- **Example URL**: `/auth/register?email=newuser@example.com`

- **Response** (200 OK):
```json
{
  "success": true,
  "message": "Registration successful",
  "token": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "base64refreshtoken...",
    "expiresAt": "2026-04-23T12:45:00Z",
    "expiresIn": 900,
    "tokenType": "Bearer"
  },
  "user": {
    "id": 3,
    "username": "newuser",
    "email": "newuser@example.com",
    "role": "User",
    "createdAt": "2026-04-23T11:00:00Z"
  }
}
```

- **Error** (400 Bad Request):
```json
{
  "success": false,
  "message": "Username already exists"
}
```

---

#### 🔄 POST `/auth/refresh`
**Refresh Access Token**

- **Method**: `POST`
- **Auth**: ❌ Không cần
- **Body**:
```json
{
  "refreshToken": "base64refreshtoken..."
}
```

- **Response** (200 OK):
```json
{
  "success": true,
  "message": "Token refreshed successfully",
  "token": {
    "accessToken": "newAccessToken...",
    "refreshToken": "newRefreshToken...",
    "expiresAt": "2026-04-23T13:00:00Z",
    "expiresIn": 900,
    "tokenType": "Bearer"
  },
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@example.com",
    "role": "Admin",
    "createdAt": "2026-04-23T10:00:00Z"
  }
}
```

- **Error** (401 Unauthorized):
```json
{
  "success": false,
  "message": "Invalid or expired refresh token"
}
```

---

#### 🚪 POST `/auth/logout`
**Đăng xuất người dùng**

- **Method**: `POST`
- **Auth**: ✅ **Yêu cầu** (Bearer Token)
- **Headers**:
```
Authorization: Bearer <access_token>
```

- **Response** (200 OK):
```json
{
  "success": true,
  "message": "Logout successful"
}
```

- **Error** (401 Unauthorized):
```json
{
  "success": false,
  "message": "Invalid token"
}
```

---

#### 👤 GET `/auth/me`
**Lấy thông tin người dùng hiện tại**

- **Method**: `GET`
- **Auth**: ✅ **Yêu cầu** (Bearer Token)
- **Headers**:
```
Authorization: Bearer <access_token>
```

- **Response** (200 OK):
```json
{
  "id": 1,
  "username": "admin",
  "email": "admin@example.com",
  "role": "Admin",
  "createdAt": "2026-04-23T10:00:00Z"
}
```

- **Error** (401 Unauthorized):
```json
{
  "isAuthenticated": false
}
```

---

#### ✅ GET `/auth/check`
**Kiểm tra trạng thái xác thực**

- **Method**: `GET`
- **Auth**: ❌ Không bắt buộc
- **Response** (200 OK - Đã xác thực):
```json
{
  "isAuthenticated": true,
  "username": "admin",
  "role": "Admin",
  "email": "admin@example.com"
}
```

- **Response** (401 Unauthorized - Chưa xác thực):
```json
{
  "isAuthenticated": false
}
```

---

### 2️⃣ **Admin Endpoints** (`/api/admin`)

> ⚠️ **Yêu cầu**: Chỉ Admin mới có thể truy cập

#### 👥 GET `/admin/users`
**Lấy danh sách tất cả người dùng**

- **Method**: `GET`
- **Auth**: ✅ **Yêu cầu** (Admin Role)
- **Headers**:
```
Authorization: Bearer <admin_token>
```

- **Response** (200 OK):
```json
[
  {
    "id": 1,
    "username": "admin",
    "email": "admin@example.com",
    "role": "Admin",
    "createdAt": "2026-04-23T10:00:00Z"
  },
  {
    "id": 2,
    "username": "user",
    "email": "user@example.com",
    "role": "User",
    "createdAt": "2026-04-23T10:30:00Z"
  }
]
```

- **Error** (403 Forbidden):
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "Forbidden",
  "status": 403
}
```

---

#### 👤 GET `/admin/users/{userId}`
**Lấy thông tin chi tiết người dùng**

- **Method**: `GET`
- **Auth**: ✅ **Yêu cầu** (Admin Role)
- **Path Parameters**:
  - `userId`: ID của người dùng

- **Example**: `/admin/users/2`

- **Response** (200 OK):
```json
{
  "id": 2,
  "username": "user",
  "email": "user@example.com",
  "role": "User",
  "createdAt": "2026-04-23T10:30:00Z"
}
```

- **Error** (404 Not Found):
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404
}
```

---

#### 🗑️ DELETE `/admin/users/{userId}`
**Xóa người dùng**

- **Method**: `DELETE`
- **Auth**: ✅ **Yêu cầu** (Admin Role)
- **Path Parameters**:
  - `userId`: ID của người dùng

- **Example**: `/admin/users/3`

- **Response** (200 OK):
```json
{
  "message": "User deleted successfully"
}
```

- **Error** (404 Not Found):
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404
}
```

---

#### 🔱 POST `/admin/users/{userId}/make-admin`
**Cấp quyền Admin cho người dùng**

- **Method**: `POST`
- **Auth**: ✅ **Yêu cầu** (Admin Role)
- **Path Parameters**:
  - `userId`: ID của người dùng cần cấp quyền

- **Example**: `/admin/users/2/make-admin`

- **Response** (200 OK):
```json
{
  "message": "User promoted to admin successfully"
}
```

---

### 3️⃣ **User Endpoints** (`/api/user`)

> ⚠️ **Yêu cầu**: Tất cả những user đã xác thực (User hoặc Admin)

#### 📝 PUT `/user/profile`
**Cập nhật thông tin người dùng**

- **Method**: `PUT`
- **Auth**: ✅ **Yêu cầu** (Bearer Token)
- **Headers**:
```
Authorization: Bearer <access_token>
```

- **Body**:
```json
{
  "email": "newemail@example.com",
  "newPassword": null
}
```

- **Response** (200 OK):
```json
{
  "message": "Profile updated successfully"
}
```

---

#### 🔑 POST `/user/change-password`
**Đổi mật khẩu**

- **Method**: `POST`
- **Auth**: ✅ **Yêu cầu** (Bearer Token)
- **Headers**:
```
Authorization: Bearer <access_token>
```

- **Body**:
```json
{
  "oldPassword": "admin123",
  "newPassword": "newpassword456"
}
```

- **Response** (200 OK):
```json
{
  "message": "Password changed successfully"
}
```

- **Error** (400 Bad Request):
```json
{
  "message": "Old password is incorrect"
}
```

---

#### 📊 GET `/user/dashboard`
**Lấy dashboard người dùng**

- **Method**: `GET`
- **Auth**: ✅ **Yêu cầu** (Bearer Token)
- **Headers**:
```
Authorization: Bearer <access_token>
```

- **Response** (200 OK):
```json
{
  "message": "Welcome admin",
  "role": "Admin",
  "timestamp": "2026-04-23T11:45:00Z"
}
```

---

### 4️⃣ **Health Check** (`/health`)

#### 💚 GET `/health`
**Kiểm tra trạng thái service**

- **Method**: `GET`
- **Auth**: ❌ Không cần
- **Response** (200 OK):
```json
{
  "status": "healthy",
  "timestamp": "2026-04-23T11:45:00Z"
}
```

---

## 🔐 JWT Token Structure

### Access Token
- **Expires In**: 15 minutes
- **Claims**:
  - `sub` (Subject): User ID
  - `name`: Username
  - `email`: Email
  - `role`: Role (Admin/User)
  - `IsActive`: Active status

### Refresh Token
- **Expires In**: 7 days
- **Format**: Base64 random string

---

## 🛡️ Authorization Policies

### 1. **AdminOnly**
- Chỉ User có role `Admin` mới có thể truy cập
- Endpoints: `/admin/**`

### 2. **UserOnly**
- Chỉ User có role `User` mới có thể truy cập (hiện chưa được dùng)

### 3. **AdminOrUser**
- Cả Admin và User đều có thể truy cập
- Endpoints: `/user/**`

---

## 📝 Error Codes

| Status | Message | Meaning |
|--------|---------|---------|
| **400** | Invalid request | Request body không hợp lệ |
| **400** | Invalid username or password | Username hoặc password sai |
| **400** | Username already exists | Username đã được đăng ký |
| **400** | Email already exists | Email đã được đăng ký |
| **401** | Invalid token | Token không hợp lệ hoặc hết hạn |
| **401** | Unauthorized | Không được xác thực |
| **403** | Forbidden | Không có quyền truy cập |
| **404** | Not Found | Không tìm thấy resource |
| **500** | Internal Server Error | Lỗi server |

---

## 📌 Headers Phổ Biến

```
Content-Type: application/json
Authorization: Bearer <access_token>
```

---

## 🔍 Cách Sử Dụng Swagger UI

1. Chạy service: `dotnet run`
2. Mở Swagger UI: `https://localhost:7000/swagger`
3. Bấm vào endpoint muốn test
4. Bấm **"Try it out"**
5. Nhập thông tin và bấm **"Execute"**

---

## 🧪 Curl Examples

### Login
```bash
curl -X POST "https://localhost:7000/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"admin123"}'
```

### Get User Info
```bash
curl -X GET "https://localhost:7000/api/auth/me" \
  -H "Authorization: Bearer <access_token>"
```

### Get All Users (Admin)
```bash
curl -X GET "https://localhost:7000/api/admin/users" \
  -H "Authorization: Bearer <admin_token>"
```

---

## 📚 Luồng Xác Thực Tiêu Biểu

### 1. **Login Flow**
```
1. Client gửi POST /auth/login
2. Server kiểm tra username/password
3. Server tạo Access Token (15 min) + Refresh Token (7 days)
4. Client lưu tokens
5. Client dùng Access Token cho các request tiếp theo
```

### 2. **Token Refresh Flow**
```
1. Access Token hết hạn
2. Client gửi POST /auth/refresh với Refresh Token
3. Server kiểm tra Refresh Token
4. Server tạo Access Token mới
5. Client dùng Access Token mới
```

### 3. **Logout Flow**
```
1. Client gửi POST /auth/logout với Access Token
2. Server xóa Refresh Token khỏi DB
3. Client xóa tokens từ storage
```

---

## 🚀 Best Practices

1. ✅ Lưu `accessToken` trong memory (hoặc session storage)
2. ✅ Lưu `refreshToken` trong secure HTTP-only cookie hoặc localStorage
3. ✅ Gửi Access Token ở header: `Authorization: Bearer <token>`
4. ✅ Refresh token trước khi hết hạn
5. ✅ Xóa tokens khi logout
6. ✅ Kiểm tra token validity trước khi làm request
7. ❌ Không lưu tokens trong URL hoặc sessionStorage
8. ❌ Không gửi tokens trong query parameters

---

## 📞 Support

- **API Base URL**: `https://localhost:7000/api`
- **Swagger**: `https://localhost:7000/swagger`
- **Health Check**: `https://localhost:7000/health`

---

*Last Updated: April 23, 2026*

