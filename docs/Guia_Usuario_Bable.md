# Guía d'Usuariu: Paginas Amarillas del Ayuntamiento de Villaverde

## Bienbenida

Esta guía va a explicar como utiLizar el sistema de "Paginas Amarillas del Ayuntamiento de Villaverde" pa buscar y baxantar los datos de contacto y personaxes de referencia del ayuntamiento.

## Installación

### Pa Windows (.NET)
1. Baxar la ejecución o compilar el proyecto .NET
2. Ejecutar `PaginasAmarillasAytoVillaverde.exe`
3. Los datos van a guardase automáticamente en `%APPDATA%\PaginasAmarillasAytoVillaverde`

### Pa Linux (Java)
1. Asurdir Java 17 o posterior
2. Clonar o baxar el proyecto
3. Ejecutar `mvn exec:java` o ejecutar el archivu JAR compilao
4. Los datos van a guardase en `~/.config/paginas_amarillas_aytovillaverde`

## Primeros Pasos

Quando pa vegada primeira:

1. El directoriu de datos va a crease automáticu si nun esiste
2. La base de datos de contactos va a estar vació
3. Puedes baxar dende empezar a agafar contactos

## UtiLizando la Aplicación

### Menú Principal

Cuando ejecutes el programa, vas a ver el menú principal cola siguientes opcions:

1. **Agafar contacto** - Permite agafar un nuevu contactu del personal municipal
   - Vos va a preguntar: Nombre, Puesto, Teléfono, Email y Área
   - Los datos van a guardase automáticu despois d'agafar

2. **Buscar por área** - Filtraos contactos pola área departamental
   - Va a preguntar'l nome del área (p. ej. "Urbanismu", "Deporte", "Educación")
   - Van a mostrase toos los contactos d'esa área

3. **Buscar pol nombre** - Buscaos contactos pol nome de personaxe
   - Va a preguntar una parte o'l nome completu
   - Van a mostru los que coincidan

4. **Listar todos** - Mostraos toos los contactos guardaos
   - Muestra'l total y details d'un eachu contactu

5. **Sali** - Cerrar la aplicación

### Exemplos Prácticos

**Para agafar un nuevu contacto:**
```
Opción: 1
Nombre: Juan Pérez
Puesto: Concejal de Urbanismu
Teléfono: 911234567
Email: jperez@villaverde.es
Área: Urbanismu
```

**Pa buscar pola área:**
```
Opción: 2
Introducir l'area: Urbanismu
Resultado: 3 contactos trobaos
```

**Pa buscar pol nombre:**
```
Opción: 3
Introducir'l nombre: Pérez
Resultado: 1 contacto trobao
```

## Formatu de Datos

Los datos van a almacenar pola forma JSON:
- Windows: `%APPDATA%\PaginasAmarillasAytoVillaverde\datos_contacto.json`
- Linux: `~/.config/paginas_amarillas_aytovillaverde/datos_contacto.json`

Estructura d'un contactu:
```json
{
  "nombre": "Nombre Completu",
  "puesto": "Puesto o Carayera",
  "telefono": "Número de teléfonu",
  "email": "direccion@email.com",
  "área": "Nome del Área"
}
```

## Solución de Problemes

### Si'l programa nun yega a empezar:
- Verificar que tien .NET instaláu (Windows) o Java (Linux)
- Asigar que tien permisos d'entrada nel directoriu de datos

### Si los datos nun van a guardase:
- Comprobar que hai espaciu nao disk space llibre
- Verificar que'l directoriu nun ye en mode llectura sóla

### Pa restablecer la base de datos:
- Eliminar'l archivu `datos_contacto.json del directoriu de datos
- El programa va a crease una nueva base de datos vació nun nuevu reiniciu

## Característiques Técniques

- **.NET lengua**: C# .NET 10 pa Windows
- **Java lengua**: Java 17 pa Linux
- **Formatu d'almacenar**: JSON
- **Interfaz**: Consola interactiva
- **Persistencia**: Archivu local JSON

## Soporte

Problemes o sugerencies, opinor tecnicu oaxa o visita'l repostoriu ofixinal.