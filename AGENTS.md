# Reglas de Seguridad del Proyecto ATM

- **Nunca** incluyas secretos, contraseñas o cadenas de conexión en el código fuente. Usa `dotnet user-secrets` o variables de entorno.
- **Siempre** valida los datos de entrada en el backend usando FluentValidation y en el frontend con validadores de Angular.
- **Obligatorio** usar HTTPS en todos los entornos (desarrollo y producción).
- **Revisa** que las respuestas de error no expongan detalles internos de la infraestructura.
- **Verifica** que las dependencias de terceros no tengan vulnerabilidades conocidas (ej. `dotnet list package --vulnerable` o `npm audit`).