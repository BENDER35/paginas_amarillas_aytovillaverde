# Paginas Amarillas del Ayuntamiento de Villaverde

## Descripción
Esta aplicación permite buscar y gestionar los datos de contacto y personas de referencia del Ayuntamiento de Villaverde. Disponible en versiones para Windows (.NET) y Linux (Java).

## Características
- Agregar contactos de personal municipal
- Buscar por área departamental
- Buscar por nombre de persona
- Listar todos los contactos
- Guardado y carga de datos desde archivos JSON

## Versiones Disponibles

### Windows (.NET)
- Ejecutable compilado en .NET
- Almacena datos en %APPDATA%\PaginasAmarillasAytoVillaverde
- Interfaz de consola interactiva

### Linux (Java)
- Aplicación Java multiplataforma
- Almacena datos en ~/.config/paginas_amarillas_aytovillaverde
- Interfaz de consola interactiva

## Uso

### Ejecución en Windows
```cmd
cd PaginasAmarillasAytoVillaverde\bin\Debug\net10.0
PaginasAmarillasAytoVillaverde.exe
```

### Ejecución en Linux
```bash
cd PaginasAmarillasAytoVillaverde
mvn exec:java -Dexec.mainClass=com.ayto.villaverde.PaginasAmarillas
```

## Menú de Opciones
1. Agregar contacto - Añadir un nuevo contacto de personal municipal
2. Buscar por área - Filtrar contactos por área departamental
3. Buscar por nombre - Buscar contactos por nombre
4. Listar todos - Mostrar todos los contactos guardados
5. Salir - Cerrar la aplicación

## Datos de Contacto
La aplicación almacena información incluyendo:
- Nombre de la persona
- Puesto o cargo
- Teléfono de contacto
- Dirección de email
- Área departamental