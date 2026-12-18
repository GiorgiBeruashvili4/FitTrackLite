# FitTrackLite: REST API CI pipeline-ით

[![CI](https://github.com/GiorgiBeruashvili4/FitTrackLite/actions/workflows/ci.yml/badge.svg)](https://github.com/GiorgiBeruashvili4/FitTrackLite/actions/workflows/ci.yml)

FitTrackLite არის მცირე სასწავლო REST API ვარჯიშების აღრიცხვისთვის (C#, ASP.NET Core).
პროექტის მთავარი ნაწილია **CI pipeline** (GitHub Actions), რომელიც push-ზე და pull request-ზე ავტომატურად
ამოწმებს კოდის სტილს (lint), ატარებს ავტომატურ ტესტებს და აგებს აპლიკაციას. თუ ტესტი ან lint ჩავარდა,
pipeline წარუმატებლად მთავრდება და build არ სრულდება.

მონაცემები ინახება SQLite in-memory ბაზაში, ამიტომ ბაზის ან დამატებითი კონფიგურაციის დაყენება საჭირო არ არის.

## შინაარსი
1. [ტექნოლოგიები და არჩევის მიზეზი](#ტექნოლოგიები-და-არჩევის-მიზეზი)
2. [გარემოს მოთხოვნები](#გარემოს-მოთხოვნები)
3. [აპლიკაციის გაშვება](#აპლიკაციის-გაშვება)
4. [API endpoint-ები](#api-endpoint-ები)
5. [მოთხოვნების მაგალითები](#მოთხოვნების-მაგალითები)
6. [ტესტების გაშვება](#ტესტების-გაშვება)
7. [კოდის ხარისხის შემოწმება (lint)](#კოდის-ხარისხის-შემოწმება-lint)
8. [Build](#build)
9. [CI pipeline](#ci-pipeline)
10. [Repository-ის სტრუქტურა](#repository-ის-სტრუქტურა)
11. [უსაფრთხოება და შეზღუდვები](#უსაფრთხოება-და-შეზღუდვები)

## ტექნოლოგიები და არჩევის მიზეზი

| ხელსაწყო | დანიშნულება | არჩევის მიზეზი |
| :--- | :--- | :--- |
| C# / ASP.NET Core (.NET 10) | REST API | |
| Entity Framework Core + SQLite (in-memory) | მონაცემთა შენახვა | გარე ბაზა არ სჭირდება, ამიტომ ტესტები და CI მარტივია |
| xUnit + `WebApplicationFactory` | ავტომატური ტესტები | ტესტები აპს მეხსიერებაში უშვებს და რეალურ HTTP pipeline-ს ამოწმებს |
| `dotnet format` + `.editorconfig` | კოდის სტილის შემოწმება (lint) | შედის .NET SDK-ში, დამატებითი ხელსაწყო არ სჭირდება |
| GitHub Actions | CI pipeline | ინტეგრირებულია repository-თან, ეშვება push-ზე და pull request-ზე |

## გარემოს მოთხოვნები

* [.NET SDK 10.0](https://dotnet.microsoft.com/download) (შეამოწმეთ: `dotnet --version`)
* Git
* ბრაუზერი ან ხელსაწყო HTTP მოთხოვნებისთვის (Swagger UI, PowerShell, curl, Postman)

Docker, ბაზა ან გარემოს ცვლადები საჭირო არ არის.

## აპლიკაციის გაშვება

```bash
git clone https://github.com/GiorgiBeruashvili4/FitTrackLite.git
cd FitTrackLite
dotnet restore
dotnet run --project FitTrackLite.API
```

კონსოლში გამოჩნდება ხაზი `Now listening on: http://localhost:<პორტი>`. ეს პორტი გამოიყენეთ ბრაუზერში.
პორტი `FitTrackLite.API/Properties/launchSettings.json`-შია განსაზღვრული.

შემოწმება ბრაუზერში:

* `http://localhost:<პორტი>/health` → `{"status":"Healthy"}`
* `http://localhost:<პორტი>/api/workouts` → `[]`
* `http://localhost:<პორტი>/swagger` → Swagger UI (მხოლოდ `Development` გარემოში), სადაც POST/PUT/DELETE პირდაპირ შეგიძლიათ გამოსცადოთ

მთავარ მისამართზე (`/`) გვერდი არ არის.

## API endpoint-ები

რესურსი: **Workout** (ვარჯიში).

| მეთოდი | მისამართი | წარმატების კოდი | შეცდომის კოდები | პასუხის ძირითადი ველები |
| :--- | :--- | :---: | :--- | :--- |
| GET | `/health` | 200 | n/a | `status` (`"Healthy"`) |
| GET | `/api/workouts` | 200 | n/a | მასივი: `id`, `title`, `date`, `durationMinutes`, `notes` |
| GET | `/api/workouts/{id}` | 200 | 404 (უცნობი ID) | `id`, `title`, `date`, `durationMinutes`, `notes` |
| POST | `/api/workouts` | 201 | 400 (არავალიდური მონაცემი) | იგივე ველები, `id` ენიჭება სერვერზე |
| PUT | `/api/workouts/{id}` | 200 | 400, 404 | განახლებული ჩანაწერი |
| DELETE | `/api/workouts/{id}` | 204 | 404 | n/a |

**მოთხოვნის ველები (POST და PUT) და ვალიდაციის წესები:**

| ველი | ტიპი | წესი |
| :--- | :--- | :--- |
| `title` | string | სავალდებულოა, 3–100 სიმბოლო |
| `date` | datetime | სავალდებულოა |
| `durationMinutes` | integer | 1–600 |
| `notes` | string | არასავალდებულო, მაქსიმუმ 500 სიმბოლო |

არავალიდური მონაცემისას API აბრუნებს **400**-ს, არარსებულ ID-ზე **404**-ს. სერვერის შიდა stack trace პასუხში არ ბრუნდება.

## მოთხოვნების მაგალითები

**PowerShell:**

```powershell
# ახალი ვარჯიშის შექმნა
Invoke-RestMethod -Method Post -Uri http://localhost:<პორტი>/api/workouts `
  -ContentType "application/json" `
  -Body '{"title":"Chest Day","date":"2026-12-16T10:00:00Z","durationMinutes":60,"notes":"Bench press"}'

# სიის წამოღება
Invoke-RestMethod -Uri http://localhost:<პორტი>/api/workouts
```

**curl:**

```bash
curl -X POST http://localhost:<პორტი>/api/workouts \
  -H "Content-Type: application/json" \
  -d '{"title":"Chest Day","date":"2026-12-16T10:00:00Z","durationMinutes":60,"notes":"Bench press"}'
```

**მოსალოდნელი პასუხი (201 Created):**

```json
{
  "id": 1,
  "title": "Chest Day",
  "date": "2026-12-16T10:00:00Z",
  "durationMinutes": 60,
  "notes": "Bench press"
}
```

რეპოში არის ასევე `FitTrackLite.API/FitTrackLite.API.http` ფაილი მზა მოთხოვნებით (Visual Studio და VS Code REST Client).

## ტესტების გაშვება

```bash
dotnet test
```

ტესტები არის `FitTrackLite.Tests/WorkoutsControllerTests.cs`-ში (9 ტესტი). თითოეული ტესტი აპს მეხსიერებაში უშვებს
(`WebApplicationFactory`), ამიტომ სერვერის ხელით გაშვება საჭირო არ არის.

| # | ტესტი | რას ამოწმებს | მოსალოდნელი შედეგი |
| :-: | :--- | :--- | :--- |
| 1 | Health | `GET /health` | 200, `status = "Healthy"` |
| 2 | სია | `GET /api/workouts` | 200, JSON მასივი |
| 3 | ვალიდური POST | შექმნა სწორი მონაცემით | 201, `id > 0`, `title` ემთხვევა |
| 4 | არავალიდური POST | `title`-ის გარეშე | 400 |
| 5 | უცნობი ID | `GET /api/workouts/999999` | 404 |
| 6 | PUT | არსებული ჩანაწერის განახლება | 200 |
| 7 | DELETE | არსებული ჩანაწერის წაშლა | 204 |
| 8 | PUT უცნობ ID-ზე | `PUT /api/workouts/999999` | 404 |
| 9 | DELETE უცნობ ID-ზე | `DELETE /api/workouts/999999` | 404 |

## კოდის ხარისხის შემოწმება (lint)

CI-ში გამოყენებული იგივე შემოწმების გაშვება ლოკალურად:

```bash
dotnet format FitTrackLite.sln --verify-no-changes
```

ბრძანება არაფერს ცვლის: თუ ფაილი წესებს არ ემთხვევა, არანულოვანი exit code-ით მთავრდება.
ავტომატური გასწორება: `dotnet format FitTrackLite.sln`

მოწმდება `.editorconfig`-ის წესები:

| წესი | აღწერა |
| :--- | :--- |
| `charset = utf-8` | ფაილის კოდირება |
| `end_of_line = lf`, `insert_final_newline = true` | ხაზის დასასრული და ბოლო ცარიელი ხაზი |
| `indent_style = space`, `indent_size = 4` | ინტერვალები ტაბის ნაცვლად, 4 პოზიცია |
| `dotnet_sort_system_directives_first` | `System` using-ები პირველად |
| `csharp_style_namespace_declarations = file_scoped` | file-scoped namespace (`namespace X;`) |
| `IDE0005` (warning) | გამოუყენებელი `using`-ები |

`.gitattributes` (`*.cs text eol=lf`) უზრუნველყოფს, რომ Windows-ზე CRLF Linux-ის CI runner-ზე lint-ს არ ჩააგდებს.

## Build

```bash
dotnet restore --locked-mode
dotnet build FitTrackLite.sln --configuration Release --no-restore
dotnet publish FitTrackLite.API/FitTrackLite.API.csproj --configuration Release --no-restore --output publish
dotnet publish/FitTrackLite.API.dll
```

`dotnet publish` შედეგს `publish/` საქაღალდეში ინახავს. CI-ში იგივე ფაილები იტვირთება artifact-ად (`fittracklite-api`).
ბოლო ბრძანება გამოქვეყნებულ აპს ლოკალურად უშვებს.

**Dependency-ების ფიქსაცია:** `Directory.Build.props` რთავს NuGet lock ფაილებს. `packages.lock.json` არსებობს ორივე პროექტში,
`--locked-mode` კი უზრუნველყოფს, რომ პაკეტების ვერსიები ყველა გაშვებაში იგივე იყოს.

## CI pipeline

ფაილი: [`.github/workflows/ci.yml`](.github/workflows/ci.yml). ეშვება `push`-ზე და `pull_request`-ზე `main` branch-ისთვის.
**მიზანი:** ყოველი ცვლილება ავტომატურად გაიაროს შემოწმება, სანამ main-ში მოხვდება.

| Job | რას აკეთებს | წარმატების პირობა |
| :--- | :--- | :--- |
| `lint` | .NET-ის setup, `dotnet restore --locked-mode`, `dotnet format --verify-no-changes` | სტილის დარღვევა არ არის |
| `test` (`needs: lint`) | `dotnet restore --locked-mode`, `dotnet test` (Release; პროექტს თავადვე აგებს) | ყველა ტესტი გადის |
| `build` (`needs: test`) | `dotnet restore --locked-mode`, `dotnet publish`, artifact `fittracklite-api` | publish შეცდომის გარეშე სრულდება და artifact იქმნება |

`needs` ჯაჭვის გამო lint-ის ან ტესტის ჩავარდნისას `build` არ სრულდება და მთელი გაშვება წარუმატებლადაა მონიშნული.

**CI-ის შედეგების ნახვა:** GitHub → **Actions** ტაბი → გაშვება. ჩავარდნილი ტესტის შეტყობინება `test` job-ის ლოგშია,
build-ის შედეგი კი გვერდის ბოლოს, **Artifacts** სექციაში.

**CI-ის ლოკალურად გამეორება:** დეველოპერს შეუძლია pipeline-ის სამივე ეტაპი ამ თანმიმდევრობით გაუშვას:

```bash
dotnet format FitTrackLite.sln --verify-no-changes
dotnet test
dotnet publish FitTrackLite.API/FitTrackLite.API.csproj --configuration Release --output publish
```

## Repository-ის სტრუქტურა

```
FitTrackLite.sln
Directory.Build.props              NuGet lock ფაილების ჩართვა
.editorconfig                      კოდის სტილის წესები (lint)
.gitattributes                     ხაზის დასასრულის ნორმალიზაცია
.gitignore
.github/workflows/ci.yml           CI pipeline
FitTrackLite.API/
  Controllers/                     WorkoutsController
  DTOs/                            WorkoutCreateDto, WorkoutResponseDto
  Entities/                        Workout
  Data/                            AppDbContext
  Properties/launchSettings.json   ლოკალური გაშვების პროფილები
  FitTrackLite.API.http            მოთხოვნების მაგალითები
  appsettings.json
  packages.lock.json
  Program.cs
FitTrackLite.Tests/
  FitTrackApiFactory.cs            ტესტების host (in-memory ბაზა)
  WorkoutsControllerTests.cs       9 ავტომატური ტესტი
  packages.lock.json
```

## უსაფრთხოება და შეზღუდვები

* Repository-ში არ არის პაროლი, token ან პირადი გასაღები. აპლიკაცია გარე სერვისებს არ იყენებს. `appsettings.Development.json` და სხვა ლოკალური კონფიგურაციები `.gitignore`-შია.
* ტესტები SQLite in-memory ბაზაზე სრულდება და ვერ ამოწმებს სხვა ბაზის (მაგ. SQL Server) სპეციფიკურ ქცევას.
* CI-ის `build` ეტაპი ადასტურებს, რომ პროექტი წარმატებით აიგო, მაგრამ გამოქვეყნებულ აპს არ უშვებს.
* მონაცემები აპლიკაციის გადატვირთვისას იკარგება.
* ავტორიზაცია, დატვირთვის ტესტირება და production deployment პროექტში არ შედის.
* Swagger UI მხოლოდ `Development` გარემოში ჩანს.