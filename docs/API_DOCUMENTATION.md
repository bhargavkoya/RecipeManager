# API Documentation

## Table of Contents
1. [Base URL](#base-url)
2. [Authentication](#authentication)
3. [Endpoints](#endpoints)
4. [Request/Response Formats](#requestresponse-formats)
5. [Error Handling](#error-handling)
6. [Examples](#examples)

---

## Base URL

```
Development: http://localhost:5000/api
Production: https://api.yourdomain.com/api
```

---

## Authentication

All protected endpoints require a JWT token in the Authorization header:

```
Authorization: Bearer <JWT_TOKEN>
```

### Getting a Token

1. **Register**: `POST /api/auth/register`
2. **Login**: `POST /api/auth/login`
3. **OAuth Login**: `POST /api/auth/external-login`

---

## Endpoints

### Authentication Endpoints

#### Register User

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "userName": "johndoe",
  "password": "SecurePassword123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response** (200 OK):
```json
{
  "message": "Registration successful."
}
```

**Error Response** (400 Bad Request):
```json
{
  "errors": {
    "Email": ["Email already exists."],
    "UserName": ["Username already exists."]
  }
}
```

---

#### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePassword123!"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "user-id-123",
    "email": "user@example.com",
    "userName": "johndoe",
    "firstName": "John",
    "lastName": "Doe",
    "roles": ["user"]
  }
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "Invalid email or password."
}
```

---

#### External Login (OAuth)

```http
POST /api/auth/external-login
Content-Type: application/json

{
  "provider": "google",
  "idToken": "google-id-token-here"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "user-id-123",
    "email": "user@gmail.com",
    "userName": "user@gmail.com",
    "firstName": "John",
    "lastName": "Doe",
    "roles": ["user"]
  }
}
```

---

### Recipe Endpoints

#### Get Recipes (Paginated)

```http
GET /api/recipes?page=1&pageSize=10&sortBy=name
Authorization: Bearer <TOKEN>
```

**Query Parameters**:
- `page` (optional): Page number (default: 1)
- `pageSize` (optional): Items per page (default: 10)
- `sortBy` (optional): Sort field (`name`, `createdat`, default: `updatedat`)

**Response** (200 OK):
```json
{
  "items": [
    {
      "id": "recipe-id-1",
      "name": "Pasta Carbonara",
      "description": "Classic Italian pasta dish",
      "ingredients": ["Pasta", "Eggs", "Bacon", "Cheese"],
      "steps": ["Boil pasta", "Cook bacon", "Mix ingredients"],
      "cookingTimeMinutes": 30,
      "servingSize": 4,
      "difficulty": "Medium",
      "imageUrl": "https://cloudinary.com/...",
      "averageRating": 4.5,
      "ratingCount": 10,
      "createdAt": "2024-01-15T10:00:00Z",
      "updatedAt": "2024-01-20T15:30:00Z"
    }
  ],
  "pageIndex": 1,
  "totalPages": 5,
  "totalCount": 47,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

---

#### Get Recipe by ID

```http
GET /api/recipes/{id}
Authorization: Bearer <TOKEN>
```

**Response** (200 OK):
```json
{
  "id": "recipe-id-1",
  "name": "Pasta Carbonara",
  "description": "Classic Italian pasta dish",
  "ingredients": ["Pasta", "Eggs", "Bacon", "Cheese"],
  "steps": ["Boil pasta", "Cook bacon", "Mix ingredients"],
  "cookingTimeMinutes": 30,
  "servingSize": 4,
  "difficulty": "Medium",
  "imageUrl": "https://cloudinary.com/...",
  "averageRating": 4.5,
  "ratingCount": 10,
  "currentVersion": 2,
  "createdAt": "2024-01-15T10:00:00Z",
  "updatedAt": "2024-01-20T15:30:00Z"
}
```

**Error Response** (404 Not Found):
```json
{
  "message": "Recipe not found"
}
```

---

#### Search Recipes

```http
GET /api/recipes/search?q=pasta
Authorization: Bearer <TOKEN>
```

**Query Parameters**:
- `q` (required): Search query

**Response** (200 OK):
```json
[
  {
    "id": "recipe-id-1",
    "name": "Pasta Carbonara",
    "description": "...",
    // ... other fields
  }
]
```

---

#### Create Recipe

```http
POST /api/recipes
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "name": "Pasta Carbonara",
  "description": "Classic Italian pasta dish with eggs, bacon, and cheese",
  "ingredients": ["400g pasta", "4 eggs", "200g bacon", "100g parmesan cheese"],
  "steps": [
    "Boil pasta in salted water",
    "Cook bacon until crispy",
    "Mix eggs and cheese",
    "Combine pasta with bacon and egg mixture"
  ],
  "cookingTimeMinutes": 30,
  "servingSize": 4,
  "category": "Italian",
  "tags": ["pasta", "italian", "dinner"],
  "imageUrl": "https://cloudinary.com/..."
}
```

**Response** (201 Created):
```json
{
  "id": "recipe-id-1",
  "name": "Pasta Carbonara",
  // ... other fields
}
```

**Error Response** (400 Bad Request):
```json
{
  "errors": {
    "Name": ["Recipe name is required"],
    "Ingredients": ["At least one ingredient is required"]
  }
}
```

---

#### Update Recipe

```http
PUT /api/recipes/{id}
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "id": "recipe-id-1",
  "name": "Updated Pasta Carbonara",
  "description": "Updated description",
  "ingredients": ["Updated ingredients"],
  "steps": ["Updated steps"],
  "cookingTimeMinutes": 35,
  "servingSize": 6,
  "category": "Italian",
  "tags": ["pasta", "italian"]
}
```

**Response** (200 OK):
```json
{
  "id": "recipe-id-1",
  "name": "Updated Pasta Carbonara",
  // ... updated fields
}
```

**Note**: Updating a recipe creates a new version in the version history.

---

#### Delete Recipe

```http
DELETE /api/recipes/{id}
Authorization: Bearer <TOKEN>
```

**Response** (204 No Content)

**Note**: This is a soft delete. The recipe is marked as deleted but not removed from the database.

---

### Favorite Endpoints

#### Toggle Favorite

```http
POST /api/favorites
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "recipeId": "recipe-id-1"
}
```

**Response** (200 OK):
```json
{
  "isFavorite": true,
  "message": "Recipe added to favorites"
}
```

---

#### Get Favorites

```http
GET /api/favorites
Authorization: Bearer <TOKEN>
```

**Response** (200 OK):
```json
[
  {
    "id": "favorite-id-1",
    "recipe": {
      "id": "recipe-id-1",
      "name": "Pasta Carbonara",
      // ... recipe fields
    }
  }
]
```

---

### Rating Endpoints

#### Rate Recipe

```http
POST /api/ratings
Authorization: Bearer <TOKEN>
Content-Type: application/json

{
  "recipeId": "recipe-id-1",
  "value": 5
}
```

**Query Parameters**:
- `value` (required): Rating value (1-5)

**Response** (200 OK):
```json
{
  "id": "rating-id-1",
  "recipeId": "recipe-id-1",
  "userId": "user-id-123",
  "value": 5,
  "createdAt": "2024-01-20T10:00:00Z"
}
```

---

### Media Endpoints

#### Upload Image

```http
POST /api/media/upload
Authorization: Bearer <TOKEN>
Content-Type: multipart/form-data

file: <image-file>
```

**Response** (200 OK):
```json
{
  "url": "https://cloudinary.com/image-url",
  "publicId": "cloudinary-public-id"
}
```

---

## Request/Response Formats

### Request Format

All requests use JSON format:
```json
{
  "field1": "value1",
  "field2": "value2"
}
```

### Response Format

**Success Response**:
```json
{
  "data": { ... },
  "message": "Success message"
}
```

**Error Response**:
```json
{
  "errors": {
    "field1": ["Error message 1", "Error message 2"],
    "field2": ["Error message"]
  }
}
```

---

## Error Handling

### HTTP Status Codes

| Status Code | Description |
|-------------|-------------|
| 200 OK | Request successful |
| 201 Created | Resource created successfully |
| 204 No Content | Request successful, no content to return |
| 400 Bad Request | Invalid request data |
| 401 Unauthorized | Authentication required or failed |
| 403 Forbidden | Insufficient permissions |
| 404 Not Found | Resource not found |
| 500 Internal Server Error | Server error |

### Error Response Format

```json
{
  "message": "Error description",
  "errors": {
    "fieldName": ["Error message 1", "Error message 2"]
  }
}
```

---

## Examples

### Complete Workflow: Create and Retrieve Recipe

#### 1. Register User
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "userName": "johndoe",
    "password": "SecurePassword123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

#### 2. Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePassword123!"
  }'
```

#### 3. Create Recipe (with token)
```bash
curl -X POST http://localhost:5000/api/recipes \
  -H "Authorization: Bearer <TOKEN>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Pasta Carbonara",
    "description": "Classic Italian dish",
    "ingredients": ["Pasta", "Eggs", "Bacon"],
    "steps": ["Boil pasta", "Cook bacon"],
    "cookingTimeMinutes": 30,
    "servingSize": 4
  }'
```

#### 4. Get Recipes
```bash
curl -X GET "http://localhost:5000/api/recipes?page=1&pageSize=10" \
  -H "Authorization: Bearer <TOKEN>"
```

---

## Rate Limiting

Currently not implemented. Consider adding rate limiting for production.

---

## Versioning

API versioning not yet implemented. Consider adding `/api/v1/` prefix for future versions.

---

## Next Steps

- Read [AUTHENTICATION.md](./AUTHENTICATION.md) for authentication details
- Read [DATABASE_SCHEMA.md](./DATABASE_SCHEMA.md) for database structure
- Read [SETUP_GUIDE.md](./SETUP_GUIDE.md) for setup instructions
