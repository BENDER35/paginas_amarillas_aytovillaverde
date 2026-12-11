# Sardinera Mugarista: Paginas Amarillas del Ayuntamiento de Villaverde

## Orkestra Hasi

Hona hemen gardentzak eta referentziaren eauntamiento Villaverde data egonarien bilatzeko eta gestionatzeko "Paginas Amarillas del Ayuntamiento de Villaverde" sistema bat hitz egiten du.

## Instalatzea

### Windows (.NET) ban
1. Igehena altuzen edo proiektu .NET-a kompilatu
2. `PaginasAmarillasAytoVillaverde.exe`-ra klikatu
3. Data `%APPDATA%\PaginasAmarillasAytoVillaverde`-ean altuzen al da

### Linux (Java) ban
1. Java 17 edo lehena pasdatatu
2. Proiektua klonatu edo gehitu
3. `mvn exec:java` idatzi edo kompilatutako JAR-fitxategia pasatzeko
4. Data `~/.config/paginas_amarillas_aytovillaverde`-ean altuzen al da

## Hasierako Aldapa

Pertsonari handiagoan:

1. Data mappamena azken bada ere ordenatuko da
2. Mugaristen baturena bizituko da
3. Ohiko urtez practicaggarrasuna

## Systemea GUNKATU

### Menua Hampera

Programa ireki badu, hamarkadako menua ikusten duzu:

1. **Sartu Mugarist** - berria mugarist sartu dezaket municipal personnelari
   - Zure abiaraztea eman beharko da: Izena, Erabiltzaile-posta, Tel. Email, zona
   - Data altuzen badago sartzeko ondoren

2. **Zona Ahalbidetu** - mugarist zonaDeptarmentaroan altuztu
   - ZonaIzena eman behar (adib., "Urbanismo", "Deporte", "Educación")
   - Zona mugaristak altuztuan al da

3. **Izena Ahalbidetu** - izena mugarist sartu
   - Izena edo izena osoa eman behar
   - Altuztutako mugaristak erakusten dira

4. **Semua Altuztu** - gordetzako mugaristak altuztu
   - Saiten zenbakia eta bakoitzaren txokotik bideak
   - Ezkertako

5. **Iradierako** - programa bukaatuz
   - Programa itxi

### Hautak Pratikotasuna

**Mugarist berri sartu:**
```
Opcion: 1
Izena: Juan Pérez
Funtzioa: Concejala de Urbanismo
Telf.: 911234567
Email: jperez@villaverde.es
Zona: Urbanismo
```

**Zona aldatzeko:**
```
Opcion: 2
Zona sartu: Urbanismo
Ileta: 3 mugaristak aurkitu
```

**Izena aldatzeko:**
```
Opcion: 3
Izena sartu: Pérez
Ileta: 1 mugarik aurkitu
```

## Daten Formatua

Data JSON ban badu:
- Windows: `%APPDATA%\PaginasAmarillasAytoVillaverde\datos_contacto.json`
- Linux: `~/.config/paginas_amarillas_aytovillaverde/datos_contacto.json`

Mugaristen azkenena:
```json
{
  "nombre": "Izena Kopurua",
  "puesto": "Funtzioa o Karera",
  "telefono": "Teléfono zenbakia",
  "email": "email@domini.com",
  "area": "Zona Izena"
}
```

## Baliogabe

### Programa ireki ez badu:
- .NET (Windows) edo Java (Linux) pas datuari mortaratu
- Data mappamenazean idatzteko osoezkitzaera al da

### Data altuzen ez badu:
- Disk space suficiente altuatzen al da
- Mappa sola-lektua ez bada

### Datak erregistro nahasteagatik:
- `datos_contacto.json` fitxategia ezabatu datu mappamena
- Programa berriz itxera badago, baturena datu bazalean bukaatuz

## Tekniko Orain

- **.NET lengoaia**: C# .NET 10 Windowsentzat
- **Java lengoaia**: Java 17 Linuxentzat
- **Data formatua**: JSON
- **Sarrera**: Konsola interaktibena
- **Persistencia**: Lokal JSON fitxategia

## Laguntzategia

Atmaka edo sugerentzia bakoitzak, teknikoki opiniorik emateko edo ofitsialdeko repolorioan jarri.
