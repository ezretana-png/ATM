# Security Review Skill

## Descripción
Esta skill se activa cuando el usuario solicita una revisión de seguridad, auditoría de código o cuando se trabaja en la implementación de endpoints, validación de datos o configuración de CORS.

## Contexto
Aplica tanto al backend (.NET/C#) como al frontend (Angular/TypeScript).

## Checklist de Revisión

### Backend (.NET)
- [ ] ¿Los endpoints están protegidos con HTTPS?
- [ ] ¿Se validan todos los DTOs de entrada (FluentValidation)?
- [ ] ¿El manejo de errores no filtra información sensible (stack traces) en producción?
- [ ] ¿Las cadenas de conexión y secretos están fuera del código fuente (user-secrets, variables de entorno)?
- [ ] ¿Se aplica el principio de mínimo privilegio en CORS (solo orígenes permitidos)?

### Frontend (Angular)
- [ ] ¿Se evita el uso de `innerHTML` con datos no confiables (prevención de XSS)?
- [ ] ¿Las llamadas a la API usan rutas relativas o variables de entorno?
- [ ] ¿Los tokens o datos sensibles no se almacenan en `localStorage` sin cifrar?
- [ ] ¿Se validan los datos también en el cliente (además del servidor)?

### General
- [ ] ¿Las dependencias (NuGet/npm) están actualizadas y sin vulnerabilidades conocidas?
- [ ] ¿Los logs no contienen información personal (PII) o credenciales?