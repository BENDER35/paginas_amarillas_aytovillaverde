# Guía de Usuario: Paginas Amarillas del Ayuntamiento de Villaverde

## Bienvenido/a

Esta guía le explicará cómo utilizar el sistema de "Paginas Amarillas del Ayuntamiento de Villaverde" para buscar y gestionar los datos de contacto y personas de referencia del ayuntamiento.

## Instalación

### Versión para Windows (.NET)
1. Descargue el ejecutable o compile el proyecto .NET
2. Ejecute `PaginasAmarillasAytoVillaverde.exe`
3. Los datos se guardarán automáticamente en `%APPDATA%\PaginasAmarillasAytoVillaverde`

### Versión para Linux (Java)
1. Asegúrese de tener Java 17 o superior instalado
2. Clone o descargue el proyecto
3. Ejecute `mvn exec:java` o ejecute el archivo JAR compilado
4. Los datos se guardarán en `~/.config/paginas_amarillas_aytovillaverde`

## Primeros Pasos

Al iniciar la aplicación por primera vez:

1. Se creará automáticamente el directorio de datos si no existe
2. La base de datos de contactos estará vacía
3. Podrá comenzar a agregar contactos inmediatamente

## Usando la Aplicación

### Menú Principal

Al ejecutar el programa, verá el menú principal con las siguientes opciones:

1. **Agregar contacto** - Permite añadir un nuevo contacto del personal municipal
   - Se le pedirá: Nombre, Puesto, Teléfono, Email y Área
   - Los datos se guardan automáticamente después de agregar

2. **Buscar por área** - Filtrar contactos por área departamental
   - Ingrese el nombre del área (ej. "Urbanismo", "Deporte", "Educación")
   - Se mostrarán todos los contactos de ese área

3. **Buscar por nombre** - Buscar contactos por nombre de persona
   - Ingrese parte o el nombre completo
   - Se mostrarán los coincidentes

4. **Listar todos** - Mostrar todos los contactos guardados
   - Muestra el total y detalles de cada contacto

5. **Salir** - Cerrar la aplicación

### Ejemplos Prácticos

**Para agregar un nuevo contacto:**
```
Opción: 1
Nombre: Juan Pérez
Puesto: Concejal de Urbanismo
Teléfono: 911234567
Email: jperez@villaverde.es
Área: Urbanismo
```

**Para buscar por área:**
```
Opción: 2
Introduzca el área: Urbanismo
Resultado: 3 contactos encontrados
```

**Para buscar por nombre:**
```
Opción: 3
Introduzca el nombre: Pérez
Resultado: 1 contacto encontrado
```

## Formato de Datos

Los datos se almacenan en formato JSON en:
- Windows: `%APPDATA%\PaginasAmarillasAytoVillaverde\datos_contacto.json`
- Linux: `~/.config/paginas_amarillas_aytovillaverde/datos_contacto.json`

Estructura de un contacto:
```json
{
  "nombre": "Nombre Completo",
  "puesto": "Puesto o Cargo",
  "telefono": "Número de teléfono",
  "email": "direccion@email.com",
  "area": "Nombre del Área"
}
```

## Solución de Problemas

### Si la aplicación no inicia:
- Verifique que tiene .NET (Windows) o Java (Linux) instalado
- Asegúrese de tener permisos de escritura en el directorio de datos

### Si no se guardan los datos:
- Verifique que hay espacio en disco disponible
- Compruebe que el directorio no está en modo solo-lectura

### Para restablecer la base de datos:
- Elimine el archivo `datos_contacto.json` del directorio de datos
- La aplicación creará una base de datos vacía al reiniciarse

## Características Técnicas

- **Lenguaje .NET**: C# .NET 10 para Windows
- **Lenguaje Java**: Java 17 para Linux
- **Formato de almacenamiento**: JSON
- **Interfaz**: Consola interactiva
- **Persistencia**: Archivo local JSON

## Soporte

Para problemas o sugerencias, contacte con el desarrollo técnico o visite el repositorio oficial.