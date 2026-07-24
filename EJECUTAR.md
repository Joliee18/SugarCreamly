# SugarCreamly Pasteleria Digital - Guia de Ejecucion

Guia completa para ejecutar el proyecto desde cero, incluyendo instalacion de dependencias y despliegue con Docker.

---

## 1. Requisitos Previos

### 1.1 Git
```bash
# Verificar si Git esta instalado
git --version

# Si no esta instalado, descargar desde:
# https://git-scm.com/download/win
```

### 1.2 Docker Desktop
```bash
# Verificar si Docker esta instalado
docker --version
docker compose version

# Si no esta instalado:
# 1. Descargar Docker Desktop desde https://www.docker.com/products/docker-desktop/
# 2. Ejecutar el instalador
# 3. Reiniciar el computador
# 4. Abrir Docker Desktop y esperar a que indique "Docker Engine running"
```

### 1.3 .NET SDK 10 (solo si deseas compilar localmente sin Docker)
```bash
# Verificar si .NET esta instalado
dotnet --version

# Si no esta instalado, descargar desde:
# https://dotnet.microsoft.com/download/dotnet/10.0
# Seleccionar ".NET SDK" para Windows x64
```

---

## 2. Clonar el Repositorio

```bash
# Clonar el repositorio
git clone https://github.com/TU_USUARIO/SugarCreamly_PasteleriaDigital_MVC.git

# Entrar al directorio del proyecto
cd SugarCreamly_PasteleriaDigital_MVC
```

---

## 3. Ejecutar con Docker (Recomendado)

Este es el metodo principal. Docker levanta los 5 contenedores automaticamente.

### 3.1 Primer arranque (construye las imagenes)
```bash
docker compose up -d --build
```

### 3.2 Arranques siguientes (usa imagenes existentes)
```bash
docker compose up -d
```

### 3.3 Verificar que todos los contenedores estan corriendo
```bash
docker ps
```

Salida esperada:
```
NAMES                        STATUS          PORTS
sugarcreamly-mvc             Up X seconds    0.0.0.0:5050->5050/tcp
sugarcreamly-gateway         Up X seconds    0.0.0.0:5000->5000/tcp
sugarcreamly-inventory-api   Up X seconds    0.0.0.0:5003->5003/tcp
sugarcreamly-orders-api      Up X seconds    0.0.0.0:5002->5002/tcp
sugarcreamly-products-api    Up X seconds    0.0.0.0:5001->5001/tcp
```

### 3.4 Verificar salud de servicios
```bash
# Gateway
curl http://localhost:5000/health

# Products API
curl http://localhost:5001/health

# Orders API
curl http://localhost:5002/health

# Inventory API
curl http://localhost:5003/health
```

Todos deben retornar HTTP 200.

---

## 4. URLs de Acceso

| Servicio | URL | Descripcion |
|----------|-----|-------------|
| **MVC (Tienda)** | http://localhost:5050 | Interfaz principal de la tienda |
| **Gateway** | http://localhost:5000 | API Gateway (proxy reverso) |
| **Products API** | http://localhost:5001 | API de productos e ingredientes |
| **Orders API** | http://localhost:5002 | API de ordenes, tickets y usuarios |
| **Inventory API** | http://localhost:5003 | API de inventario y notificaciones |

---

## 5. Flujo de Uso

### 5.1 Registrarse
1. Ir a http://localhost:5050
2. Click en "Iniciar Sesion"
3. Click en "Registrarse aqui"
4. Completar formulario:
   - Nombre completo (solo letras, minimo 2 caracteres)
   - Correo electronico (debe contener @ y dominio valido)
   - Contrasena (minimo 8 caracteres: mayuscula, minuscula, numero y caracter especial)
   - Rol: Cliente o Trabajador
5. Click en "Crear Cuenta e Ingresar"
6. Se recibira un correo de bienvenida

### 5.2 Personalizar un Pastel
1. Ir a http://localhost:5050
2. Click en "Crear Pastel" o "Ordenar Ahora"
3. Seleccionar ingredientes (bases, rellenos, decoraciones, toppings)
4. El precio y tiempo de preparacion se actualizan en tiempo real
5. Click en "Agregar al carrito"

### 5.3 Completar la Compra
1. En la pantalla de Ticket, completar:
   - Nombre completo
   - Correo electronico
   - Telefono (exactamente 10 digitos numericos)
   - Direccion de entrega
2. Click en "Confirmar y Pagar"
3. Se recibira el ticket por correo electronico

### 5.4 Inventario (Trabajador)
1. Ir a http://localhost:5050/Inventory
2. Editar cantidades de ingredientes
3. Los valores deben ser numericos mayores o iguales a 0

---

## 6. Ejecutar sin Docker (Desarrollo Local)

Si prefieres ejecutar sin Docker, necesitas las bases de datos en Supabase (ya configuradas).

### 6.1 Restaurar dependencias
```bash
dotnet restore
```

### 6.2 Compilar
```bash
dotnet build
```

### 6.3 Ejecutar cada servicio en terminales separadas
```bash
# Terminal 1 - Gateway (puerto 5000)
dotnet run --project SugarCreamly.Gateway

# Terminal 2 - Products API (puerto 5001)
dotnet run --project SugarCreamly.Products.API

# Terminal 3 - Orders API (puerto 5002)
dotnet run --project SugarCreamly.Orders.API

# Terminal 4 - Inventory API (puerto 5003)
dotnet run --project SugarCreamly.Inventory.API

# Terminal 5 - MVC (puerto 5050)
dotnet run --project SugarCreamly_PasteleriaDigital_MVC
```

### 6.4 Abrir el navegador
```
http://localhost:5050
```

---

## 7. Ejecutar Pruebas

```bash
dotnet test SugarCreamly.Tests/SugarCreamly.Tests.csproj
```

Deberia mostrar: **51 tests correctos, 0 fallos**.

---

## 8. Comandos Utiles de Docker

```bash
# Ver logs de todos los contenedores
docker compose logs -f

# Ver logs de un servicio especifico
docker compose logs -f mvc
docker compose logs -f gateway

# Detener todos los contenedores
docker compose down

# Detener y eliminar volumes (limpia bases de datos)
docker compose down -v

# Reconstruir un servicio especifico
docker compose up -d --build mvc

# Ver el estado de los contenedores
docker compose ps
```

---

## 9. Arquitectura del Sistema

```
                   [ Navegador ]
                        |
                   http://localhost:5050
                        |
                    [ MVC (5050) ]
                   ASP.NET Core 10
                   Cookie Auth + JWT
                        |
                   http://localhost:5000
                        |
                 [ Gateway (5000) ]
                 YARP Reverse Proxy
                 JWT Validation
                        |
           +------------+------------+
           |            |            |
    Products API   Orders API   Inventory API
      (5001)        (5002)        (5003)
       JWT           JWT           JWT
       Auth          Auth          Auth
           |            |            |
    Supabase DB   Supabase DB   Supabase DB
    (products)    (orders)      (inventory)
```

### Servicios
- **MVC**: Interfaz web con Razor Views, Tailwind CSS
- **Gateway**: Proxy reverso YARP, validacion JWT, circuit breaker
- **Products API**: Catalogo de pasteles, cupcakes, galletas, ingredientes
- **Orders API**: Gestion de ordenes, tickets, usuarios
- **Inventory API**: Control de stock, notificaciones por correo (SendGrid SMTP)

### Bases de datos (Supabase)
- `sugarcreamly_products`: Productos, ingredientes, recetas
- `sugarcreamly_orders`: Ordenes, tickets, usuarios
- `sugarcreamly_inventory`: Inventario, logs de notificaciones

---

## 10. Validaciones de Formulario

| Campo | Regla |
|-------|-------|
| **Nombre** | Minimo 2 caracteres, solo letras, espacios, guiones y puntos |
| **Correo** | Formato email valido (debe contener @ y dominio como .com, .edu.mx) |
| **Contrasena** | Minimo 8 caracteres, 1 mayuscula + 1 minuscula + 1 numero + 1 caracter especial |
| **Telefono** | Exactamente 10 digitos numericos |
| **Direccion** | Minimo 5 caracteres |
| **Stock/Cantidad** | Numero mayor o igual a 0 |

Las validaciones funcionan en 3 capas:
1. **Cliente**: JavaScript en tiempo real (feedback inmediato)
2. **Servidor MVC**: FormValidator + Data Annotations en ViewModels
3. **API**: Data Annotations en DTOs (RegisterRequest, LoginRequest)

---

## 11. Seguridad

- **JWT**: Tokens con HMAC-SHA256, expiran en 60 minutos
- **Cookies HttpOnly**: El token JWT se almacena en cookie HttpOnly + Secure + SameSite=Strict
- **Anti-CSRF**: Todos los formularios incluyen `AntiForgeryToken`
- **Anti-XSS**: Sanitizacion de entradas (escaping de caracteres especiales)
- **Anti-SQL-Injection**: Entity Framework Core usa parameterized queries + regex detector de patrones SQL
- **Circuit Breaker**: Polly para tolerancia a fallos entre servicios

---

## 12. Solucion de Problemas

### Los contenedores no inician
```bash
# Verificar que Docker Desktop esta corriendo
docker info

# Ver logs de errores
docker compose logs
```

### Puerto ya en uso
```bash
# Encontrar proceso usando el puerto (Windows)
netstat -ano | findstr :5050

# Matar el proceso
taskkill /PID <PID> /F
```

### Error de conexion a bases de datos
Las bases de datos estan en Supabase cloud. Se requiere conexion a internet.
Las credenciales ya estan configuradas en `appsettings.json` y `docker-compose.yml`.

### Reconstruir desde cero
```bash
docker compose down
docker system prune -f
docker compose up -d --build
```

---

## 13. Puertos del Proyecto

| Puerto | Servicio |
|--------|----------|
| 5000 | Gateway (API Gateway) |
| 5001 | Products API |
| 5002 | Orders API |
| 5003 | Inventory API |
| 5050 | MVC (Tienda Web) |
