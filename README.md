# Nonogram Generator - Project Summary

## ? Status: COMPLETED & WORKING

All tests passing (5/5) ?
Project builds successfully ?

## Architecture

Aplikacja zosta³a zbudowana zgodnie z zasadami **Clean Architecture** i **SOLID**:

### Warstwa Domain (Domena)
- `Domain/Nonogram/Models/NonogramGrid.cs` - Model siatki nonogramu
- `Domain/Nonogram/Models/NonogramClues.cs` - Model wskazówek (clues)
- `Domain/Nonogram/Models/NonogramGenerationOptions.cs` - Opcje przetwarzania obrazu
- `Domain/Nonogram/Services/INonogramGenerator.cs` - Interfejs generatora

### Warstwa Infrastructure (Infrastruktura)
- `Infrastructure/Nonogram/ImageSharpNonogramGenerator.cs` - Implementacja generatora u¿ywaj¹ca ImageSharp
  - Konwersja obrazu na binarn¹ siatkê (czarno-bia³¹)
  - **Zaawansowane przetwarzanie obrazu:**
    - Konwersja do skali szaroœci
    - Regulacja jasnoœci
    - Zwiêkszenie kontrastu
    - Inteligentne kadrowanie (zachowanie proporcji)
    - Wysokiej jakoœci skalowanie (Lanczos3)
    - Opcjonalna detekcja krawêdzi
    - Progowanie binarne
  - Generowanie wskazówek dla wierszy i kolumn

### Warstwa Application (Aplikacja)
- `Application/Nonogram/Services/INonogramRenderingService.cs` - Interfejs renderowania
- `Application/Nonogram/Services/ImageSharpNonogramRenderingService.cs` - Renderowanie nonogramu do JPEG
  - Rysowanie siatki z pogrubieniem co 5 linii
  - Wype³nianie komórek (preview rozwi¹zania)
  - Dodawanie wskazówek liczbowych dla wierszy i kolumn

### Warstwa API
- `Api/Controllers/NonogramController.cs` - Kontroler REST API
- `Api/Models/GenerateNonogramRequest.cs` - Model ¿¹dania z opcjami
- `Program.cs` - Konfiguracja DI i middleware

## Endpoint API

### POST /api/nonogram/generate

**Request:**
- Content-Type: `multipart/form-data`
- Parameters:
  - `rows` (int) - liczba wierszy nonogramu
  - `columns` (int) - liczba kolumn nonogramu  
  - `imageFile` (IFormFile) - plik obrazka
  - `contrast` (float, default: 1.5) - kontrast (1.0 = bez zmiany, wy¿ej = wiêcej kontrastu)
  - `threshold` (float, default: 0.5) - próg binaryzacji (0.0-1.0, ni¿ej = wiêcej czarnych pikseli)
  - `brightness` (float, default: 0.0) - jasnoœæ (-1.0 do 1.0)
  - `useEdgeDetection` (bool, default: false) - detekcja krawêdzi (przydatne dla zdjêæ)

**Response:**
- Content-Type: `image/jpeg`
- Zwraca obraz JPEG z wygenerowanym nonogramem (siatka + wskazówki)

**Przyk³ad u¿ycia (podstawowy):**
```bash
curl -X POST http://localhost:5000/api/nonogram/generate \
  -F "rows=50" \
  -F "columns=50" \
  -F "imageFile=@photo.jpg"
```

**Przyk³ad u¿ycia (z opcjami dla du¿ych zdjêæ):**
```bash
curl -X POST http://localhost:5000/api/nonogram/generate \
  -F "rows=50" \
  -F "columns=50" \
  -F "contrast=2.0" \
  -F "threshold=0.45" \
  -F "brightness=0.1" \
  -F "useEdgeDetection=true" \
  -F "imageFile=@large_photo.jpg"
```

## Rozwi¹zanie problemu z du¿ymi zdjêciami

Dla zdjêæ o wysokiej rozdzielczoœci (np. 3024x4032) generuj¹cych ma³e nonogramy (50x50):

### Automatyczne ulepszenia:
1. **Inteligentne kadrowanie** - zachowuje proporcje, przycina nadmiar
2. **Lanczos3 resampling** - wysokiej jakoœci algorytm skalowania (zamiast NearestNeighbor)
3. **Zwiêkszony kontrast** (default: 1.5x) - lepiej widoczne szczegó³y
4. **Progowanie binarne** - czyste czarno-bia³e piksele

### Dostrajalne parametry:
- **`contrast`**: Zwiêksz do 2.0-2.5 dla zdjêæ o niskim kontraœcie
- **`threshold`**: 
  - Obni¿ do 0.3-0.4 jeœli za du¿o bia³ych obszarów
  - Podnieœ do 0.6-0.7 jeœli za du¿o czarnych obszarów
- **`brightness`**: +0.1 do +0.3 dla ciemnych zdjêæ, -0.1 do -0.3 dla jasnych
- **`useEdgeDetection`**: `true` dla zdjêæ z wyraŸnymi konturami (portrety, obiekty)

## Testy

### NonogramGenerator.Tests/NonogramGeneratorGeneratorTests.cs
1. `Generate_BlackImage_AllCellsFilled` - test ca³kowicie czarnego obrazu
2. `Generate_WhiteImage_NoCellsFilled` - test ca³kowicie bia³ego obrazu
3. `Generate_SimplePattern_CorrectClues` - test wzoru mieszanego z weryfikacj¹ wskazówek

### NonogramGenerator.Tests/NonogramRenderingServiceTests.cs
1. `RenderToJpeg_ReturnsStreamAtStartAndNotEmpty` - test czy renderowanie zwraca poprawny stream
2. `RenderToJpeg_JpegSignature` - test czy wygenerowany plik ma sygnaturê JPEG

## Technologie

- **.NET 8**
- **SixLabors.ImageSharp 3.1.5** - przetwarzanie obrazów
- **SixLabors.ImageSharp.Drawing 2.0.0** - rysowanie grafiki
- **SixLabors.Fonts 2.0.0** - renderowanie tekstu
- **Swashbuckle.AspNetCore 6.6.2** - Swagger/OpenAPI
- **xUnit 2.6.6** - testy jednostkowe

## Zasady SOLID

- **S**ingle Responsibility - ka¿da klasa ma jedn¹ odpowiedzialnoœæ
  - `ImageSharpNonogramGenerator` - tylko generowanie siatki i wskazówek
  - `ImageSharpNonogramRenderingService` - tylko renderowanie do obrazu
  
- **O**pen/Closed - otwarte na rozszerzenia przez interfejsy i opcje konfiguracji
  - `INonogramGenerator`, `INonogramRenderingService`
  - `NonogramGenerationOptions` - rozszerzalne bez zmiany kodu
  
- **L**iskov Substitution - implementacje mo¿na podmieniæ bez wp³ywu na dzia³anie
  
- **I**nterface Segregation - ma³e, wyspecjalizowane interfejsy
  
- **D**ependency Inversion - zale¿noœci przez abstrakcje (interfejsy) wstrzykiwane przez DI

## Struktura katalogów

```
nonogram_generator/
??? Domain/
?   ??? Nonogram/
?       ??? Models/
?       ?   ??? NonogramGrid.cs
?       ?   ??? NonogramClues.cs
?       ?   ??? NonogramGenerationOptions.cs
?       ??? Services/
?           ??? INonogramGenerator.cs
??? Infrastructure/
?   ??? Nonogram/
?       ??? ImageSharpNonogramGenerator.cs
??? Application/
?   ??? Nonogram/
?       ??? Services/
?           ??? INonogramRenderingService.cs
?           ??? ImageSharpNonogramRenderingService.cs
??? Api/
?   ??? Controllers/
?   ?   ??? NonogramController.cs
?   ??? Models/
?       ??? GenerateNonogramRequest.cs
??? Program.cs
??? NonogramGenerator.Tests/
    ??? NonogramGeneratorGeneratorTests.cs
    ??? NonogramRenderingServiceTests.cs
```

## Jak uruchomiæ

```bash
# Restore packages
dotnet restore

# Build
dotnet build

# Run tests
dotnet test

# Run application
dotnet run

# Aplikacja dostêpna pod:
# https://localhost:7201
# Swagger UI: https://localhost:7201/swagger
```

## Wskazówki optymalizacji dla ró¿nych typów obrazów

### Zdjêcia (portrety, krajobrazy):
```
contrast: 2.0
threshold: 0.45
brightness: 0.0-0.2
useEdgeDetection: true
```

### Proste grafiki/logo:
```
contrast: 1.5
threshold: 0.5
brightness: 0.0
useEdgeDetection: false
```

### Ciemne obrazy:
```
contrast: 2.5
threshold: 0.4
brightness: 0.3
useEdgeDetection: false
```

### Jasne obrazy:
```
contrast: 1.8
threshold: 0.6
brightness: -0.2
useEdgeDetection: false
```

## Uwagi

- ImageSharp 3.1.5 ma znane vulnerabilities - do rozwa¿enia upgrade w produkcji
- Lanczos3 daje najlepsz¹ jakoœæ przy skalowaniu, ale jest wolniejszy (dla warsztatów OK)
- Progowanie binarne zapewnia czyste czarno-bia³e piksele (brak odcieni szaroœci)
- Inteligentne kadrowanie zachowuje proporcje - ¿adna czêœæ obrazu nie jest rozci¹gana

## Mo¿liwe rozszerzenia (na warsztaty - naruszenia clean code)

1. ? Dodanie logiki prezentacji do kontrolera (naruszenie SRP)
2. ? Hardkodowanie wartoœci progów (naruszenie OCP)
3. ? Tight coupling - bezpoœrednie u¿ycie ImageSharp zamiast abstrakcji
4. ? God class - po³¹czenie generatora i renderera w jedn¹ klasê
5. ? Magiczne liczby zamiast Named Constants
6. ? Brak walidacji wejœcia
7. ? Z³e nazewnictwo (a, b, c zamiast rows, columns, threshold)
