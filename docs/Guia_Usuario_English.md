# User Guide: Paginas Amarillas del Ayuntamiento de Villaverde

## Welcome

This guide will explain how to use the "Paginas Amarillas del Ayuntamiento de Villaverde" system to search and manage contact data and reference persons from the city council.

## Installation

### Windows (.NET) Version
1. Download the executable or compile the .NET project
2. Run `PaginasAmarillasAytoVillaverde.exe`
3. Data will be automatically saved in `%APPDATA%\PaginasAmarillasAytoVillaverde`

### Linux (Java) Version
1. Ensure Java 17 or higher is installed
2. Clone or download the project
3. Run `mvn exec:java` or execute the compiled JAR file
4. Data will be saved in `~/.config/paginas_amarillas_aytovillaverde`

## Getting Started

On first launch:

1. The data directory will be automatically created if it doesn't exist
2. The contact database will be empty
3. You can start adding contacts immediately

## Using the Application

### Main Menu

When you run the program, you'll see the main menu with these options:

1. **Add Contact** - Allows adding a new municipal staff contact
   - You'll be prompted: Name, Position, Phone, Email and Area
   - Data is automatically saved after adding

2. **Search by Area** - Filter contacts by department
   - Enter the area name (e.g., "Urbanism", "Sports", "Education")
   - All contacts from that area will be displayed

3. **Search by Name** - Search contacts by person's name
   - Enter part or the full name
   - Matching contacts will be displayed

4. **List All** - Show all saved contacts
   - Displays total and details of each contact

5. **Exit** - Close the application

### Practical Examples

**To add a new contact:**
```
Option: 1
Name: Juan Pérez
Position: City Councilor for Urbanism
Phone: 911234567
Email: jperez@villaverde.es
Area: Urbanism
```

**To search by area:**
```
Option: 2
Enter area: Urbanism
Result: 3 contacts found
```

**To search by name:**
```
Option: 3
Enter name: Pérez
Result: 1 contact found
```

## Data Format

Data is stored in JSON format:
- Windows: `%APPDATA%\PaginasAmarillasAytoVillaverde\datos_contacto.json`
- Linux: `~/.config/paginas_amarillas_aytovillaverde/datos_contacto.json`

Structure of a contact:
```json
{
  "name": "Full Name",
  "position": "Position or Title",
  "phone": "Phone number",
  "email": "email@address.com",
  "area": "Area Name"
}
```

## Troubleshooting

### If the application doesn't start:
- Verify you have .NET installed (Windows) or Java (Linux)
- Ensure you have write permissions to the data directory

### If data isn't being saved:
- Check that there's sufficient disk space
- Verify the directory isn't in read-only mode

### To reset the database:
- Delete the `datos_contacto.json` file from the data directory
- The application will create a new empty database on restart

## Technical Features

- **.NET Language**: C# .NET 10 for Windows
- **Java Language**: Java 17 for Linux
- **Storage Format**: JSON
- **Interface**: Interactive console
- **Persistence**: Local JSON file

## Support

For issues or suggestions, contact technical development or visit the official repository.