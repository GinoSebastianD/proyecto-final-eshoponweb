# Contrato de API

Contrato generado por Swagger/NSwag desde la aplicación; consultar el JSON completo para restricciones de esquema.

## POST `/api/users`

Módulo: UserManagementEndpoints.

- Cuerpo: `{"x-name": "CreateUserRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/CreateUserRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## PUT `/api/users`

Módulo: UserManagementEndpoints.

- Cuerpo: `{"x-name": "UpdateUserRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/UpdateUserRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/users`

Módulo: UserManagementEndpoints.

- Respuestas: 200 Success, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## DELETE `/api/users/{userId}`

Módulo: UserManagementEndpoints.

- Parámetro `userId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 204 No Content, 404 Not Found, 400 Bad Request, 409 , 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/users/{userId}`

Módulo: UserManagementEndpoints.

- Parámetro `userId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## PUT `/api/users/{userId}/roles`

Módulo: UserManagementEndpoints.

- Parámetro `userId` (path): obligatorio, `{"type": "string"}`.

- Cuerpo: `{"x-name": "SaveRolesForUserRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/SaveRolesForUserRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 404 Not Found, 400 Bad Request, 409 , 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/users/{userId}/roles`

Módulo: UserManagementEndpoints.

- Parámetro `userId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/users/name/{userName}`

Módulo: UserManagementEndpoints.

- Parámetro `userName` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## DELETE `/api/roles/{roleId}/members/{userId}`

Módulo: RoleManagementEndpoints.

- Parámetro `roleId` (path): obligatorio, `{"type": "string"}`.

- Parámetro `userId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 204 No Content, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/roles/{roleName}/members`

Módulo: RoleManagementEndpoints.

- Parámetro `roleName` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## POST `/api/roles`

Módulo: RoleManagementEndpoints.

- Cuerpo: `{"x-name": "CreateRoleRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/CreateRoleRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/roles`

Módulo: RoleManagementEndpoints.

- Respuestas: 200 Success, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## PUT `/api/roles`

Módulo: RoleManagementEndpoints.

- Cuerpo: `{"x-name": "UpdateRoleRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/UpdateRoleRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## DELETE `/api/roles/{roleId}`

Módulo: RoleManagementEndpoints.

- Parámetro `roleId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 204 No Content, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/roles/{roleId}`

Módulo: RoleManagementEndpoints.

- Parámetro `roleId` (path): obligatorio, `{"type": "string"}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Administrators"]}]`.

## GET `/api/catalog-types`

Módulo: CatalogTypeEndpoints.

- Respuestas: 200 Success.

- Autorización declarada: `[]`.

## GET `/api/catalog-items/{catalogItemId}`

Módulo: CatalogItemEndpoints.

- Parámetro `catalogItemId` (path): obligatorio, `{"type": "integer", "format": "int32"}`.

- Respuestas: 200 Success, 404 Not Found.

- Autorización declarada: `[]`.

## DELETE `/api/catalog-items/{catalogItemId}`

Módulo: CatalogItemEndpoints.

- Parámetro `catalogItemId` (path): obligatorio, `{"type": "integer", "format": "int32"}`.

- Respuestas: 204 No Content, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Product Managers"]}]`.

## GET `/api/catalog-items`

Módulo: CatalogItemEndpoints.

- Parámetro `pageSize` (query): obligatorio, `{"type": "integer", "format": "int32"}`.

- Parámetro `pageIndex` (query): obligatorio, `{"type": "integer", "format": "int32"}`.

- Parámetro `catalogBrandId` (query): opcional, `{"type": "integer", "format": "int32", "nullable": true}`.

- Parámetro `catalogTypeId` (query): opcional, `{"type": "integer", "format": "int32", "nullable": true}`.

- Respuestas: 200 Success.

- Autorización declarada: `[]`.

## POST `/api/catalog-items`

Módulo: CatalogItemEndpoints.

- Cuerpo: `{"x-name": "CreateCatalogItemRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/CreateCatalogItemRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Product Managers"]}]`.

## PUT `/api/catalog-items`

Módulo: CatalogItemEndpoints.

- Cuerpo: `{"x-name": "UpdateCatalogItemRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/UpdateCatalogItemRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success, 404 Not Found, 401 Unauthorized, 403 Forbidden.

- Autorización declarada: `[{"Bearer": ["Product Managers"]}]`.

## GET `/api/catalog-brands`

Módulo: CatalogBrandEndpoints.

- Respuestas: 200 Success.

- Autorización declarada: `[]`.

## POST `/api/authenticate`

Módulo: AuthEndpoints.

- Cuerpo: `{"x-name": "AuthenticateRequest", "description": "", "content": {"application/json": {"schema": {"$ref": "#/components/schemas/AuthenticateRequest"}}}, "required": true, "x-position": 1}`.

- Respuestas: 200 Success.

- Autorización declarada: `[]`.

## Esquemas

### CreateUserResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "userId": {
          "type": "string"
        }
      }
    }
  ]
}
```

### BaseResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseMessage"
    },
    {
      "type": "object",
      "x-abstract": true,
      "additionalProperties": false
    }
  ]
}
```

### BaseMessage
```json
{
  "type": "object",
  "x-abstract": true,
  "additionalProperties": false
}
```

### CreateUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "user": {
          "$ref": "#/components/schemas/UserDto"
        }
      }
    }
  ]
}
```

### UserDto
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "string"
    },
    "userName": {
      "type": "string",
      "nullable": true
    },
    "email": {
      "type": "string",
      "nullable": true
    },
    "emailConfirmed": {
      "type": "boolean"
    },
    "phoneNumber": {
      "type": "string",
      "nullable": true
    },
    "phoneNumberConfirmed": {
      "type": "boolean"
    },
    "twoFactorEnabled": {
      "type": "boolean"
    },
    "lockoutEnd": {
      "type": "string",
      "format": "date-time",
      "nullable": true
    }
  }
}
```

### BaseRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseMessage"
    },
    {
      "type": "object",
      "x-abstract": true,
      "additionalProperties": false
    }
  ]
}
```

### DeleteUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### SaveRolesForUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "rolesToAdd": {
          "type": "array",
          "items": {
            "type": "string"
          }
        },
        "rolesToRemove": {
          "type": "array",
          "items": {
            "type": "string"
          }
        }
      }
    }
  ]
}
```

### UpdateUserResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "user": {
          "$ref": "#/components/schemas/ApplicationUser"
        }
      }
    }
  ]
}
```

### ApplicationUser
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/IdentityUser"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### IdentityUser
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/IdentityUserOfString"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### IdentityUserOfString
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "string",
      "nullable": true
    },
    "userName": {
      "type": "string",
      "nullable": true
    },
    "normalizedUserName": {
      "type": "string",
      "nullable": true
    },
    "email": {
      "type": "string",
      "nullable": true
    },
    "normalizedEmail": {
      "type": "string",
      "nullable": true
    },
    "emailConfirmed": {
      "type": "boolean"
    },
    "passwordHash": {
      "type": "string",
      "nullable": true
    },
    "securityStamp": {
      "type": "string",
      "nullable": true
    },
    "concurrencyStamp": {
      "type": "string",
      "nullable": true
    },
    "phoneNumber": {
      "type": "string",
      "nullable": true
    },
    "phoneNumberConfirmed": {
      "type": "boolean"
    },
    "twoFactorEnabled": {
      "type": "boolean"
    },
    "lockoutEnd": {
      "type": "string",
      "format": "date-time",
      "nullable": true
    },
    "lockoutEnabled": {
      "type": "boolean"
    },
    "accessFailedCount": {
      "type": "integer",
      "format": "int32"
    }
  }
}
```

### UpdateUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "user": {
          "$ref": "#/components/schemas/UserDto"
        }
      }
    }
  ]
}
```

### GetUserResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "user": {
          "$ref": "#/components/schemas/UserDto"
        }
      }
    }
  ]
}
```

### GetByIdUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### GetByUserNameUserRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### GetRolesByUserIdRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### UserListResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "users": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/UserDto"
          }
        }
      }
    }
  ]
}
```

### DeleteUserFromRoleRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### GetRoleMembershipResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "roleMembers": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/ApplicationUser"
          }
        }
      }
    }
  ]
}
```

### GetRoleMembershipRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### CreateRoleResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "role": {
          "$ref": "#/components/schemas/IdentityRole"
        }
      }
    }
  ]
}
```

### IdentityRole
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/IdentityRoleOfString"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### IdentityRoleOfString
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "string",
      "nullable": true
    },
    "name": {
      "type": "string",
      "nullable": true
    },
    "normalizedName": {
      "type": "string",
      "nullable": true
    },
    "concurrencyStamp": {
      "type": "string",
      "nullable": true
    }
  }
}
```

### CreateRoleRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "name": {
          "type": "string"
        }
      }
    }
  ]
}
```

### DeleteRoleRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### GetByIdRoleResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "role": {
          "$ref": "#/components/schemas/IdentityRole"
        }
      }
    }
  ]
}
```

### GetByIdRoleRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### RoleListResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "roles": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/IdentityRole"
          }
        }
      }
    }
  ]
}
```

### UpdateRoleResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "role": {
          "$ref": "#/components/schemas/IdentityRole"
        }
      }
    }
  ]
}
```

### UpdateRoleRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "name": {
          "type": "string"
        },
        "id": {
          "type": "string"
        }
      }
    }
  ]
}
```

### ListCatalogTypesResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogTypes": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/CatalogTypeDto"
          }
        }
      }
    }
  ]
}
```

### CatalogTypeDto
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "integer",
      "format": "int32"
    },
    "name": {
      "type": "string"
    }
  }
}
```

### GetByIdCatalogItemResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogItem": {
          "$ref": "#/components/schemas/CatalogItemDto"
        }
      }
    }
  ]
}
```

### CatalogItemDto
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "integer",
      "format": "int32"
    },
    "name": {
      "type": "string"
    },
    "description": {
      "type": "string"
    },
    "price": {
      "type": "number",
      "format": "decimal"
    },
    "pictureUri": {
      "type": "string"
    },
    "catalogTypeId": {
      "type": "integer",
      "format": "int32"
    },
    "catalogBrandId": {
      "type": "integer",
      "format": "int32"
    }
  }
}
```

### GetByIdCatalogItemRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### ListPagedCatalogItemResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogItems": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/CatalogItemDto"
          }
        },
        "pageCount": {
          "type": "integer",
          "format": "int32"
        }
      }
    }
  ]
}
```

### ListPagedCatalogItemRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### CreateCatalogItemResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogItem": {
          "$ref": "#/components/schemas/CatalogItemDto"
        }
      }
    }
  ]
}
```

### CreateCatalogItemRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogBrandId": {
          "type": "integer",
          "format": "int32"
        },
        "catalogTypeId": {
          "type": "integer",
          "format": "int32"
        },
        "description": {
          "type": "string"
        },
        "name": {
          "type": "string"
        },
        "pictureUri": {
          "type": "string"
        },
        "pictureBase64": {
          "type": "string"
        },
        "pictureName": {
          "type": "string"
        },
        "price": {
          "type": "number",
          "format": "decimal"
        }
      }
    }
  ]
}
```

### DeleteCatalogItemRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false
    }
  ]
}
```

### UpdateCatalogItemResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogItem": {
          "$ref": "#/components/schemas/CatalogItemDto"
        }
      }
    }
  ]
}
```

### UpdateCatalogItemRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "required": [
        "description",
        "name"
      ],
      "properties": {
        "id": {
          "type": "integer",
          "format": "int32",
          "maximum": 10000.0,
          "minimum": 1.0
        },
        "catalogBrandId": {
          "type": "integer",
          "format": "int32",
          "maximum": 10000.0,
          "minimum": 1.0
        },
        "catalogTypeId": {
          "type": "integer",
          "format": "int32",
          "maximum": 10000.0,
          "minimum": 1.0
        },
        "description": {
          "type": "string",
          "minLength": 1
        },
        "name": {
          "type": "string",
          "minLength": 1
        },
        "pictureBase64": {
          "type": "string"
        },
        "pictureUri": {
          "type": "string"
        },
        "pictureName": {
          "type": "string"
        },
        "price": {
          "type": "number",
          "format": "decimal",
          "maximum": 10000.0,
          "minimum": 0.01
        }
      }
    }
  ]
}
```

### ListCatalogBrandsResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "catalogBrands": {
          "type": "array",
          "items": {
            "$ref": "#/components/schemas/CatalogBrandDto"
          }
        }
      }
    }
  ]
}
```

### CatalogBrandDto
```json
{
  "type": "object",
  "additionalProperties": false,
  "properties": {
    "id": {
      "type": "integer",
      "format": "int32"
    },
    "name": {
      "type": "string"
    }
  }
}
```

### AuthenticateResponse
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseResponse"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "result": {
          "type": "boolean"
        },
        "token": {
          "type": "string"
        },
        "username": {
          "type": "string"
        },
        "isLockedOut": {
          "type": "boolean"
        },
        "isNotAllowed": {
          "type": "boolean"
        },
        "requiresTwoFactor": {
          "type": "boolean"
        }
      }
    }
  ]
}
```

### AuthenticateRequest
```json
{
  "allOf": [
    {
      "$ref": "#/components/schemas/BaseRequest"
    },
    {
      "type": "object",
      "additionalProperties": false,
      "properties": {
        "username": {
          "type": "string"
        },
        "password": {
          "type": "string"
        }
      }
    }
  ]
}
```
