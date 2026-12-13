\# CinemaApp — Kinoteatr Bilet Kassası



.NET 10 üzərində 3 qatlı (N-Tier) arxitektura ilə yazılmış kinoteatr bilet kassası konsol tətbiqi.



\## Arxitektura

\- \*\*CinemaApp.DAL\*\* — `Movie`, `Session`, `Ticket` modelləri, repository interfeysləri, `InMemory` (`static` siyahılar) və `.txt` fayl (`Documents\\CinemaApp`, `InvariantCulture`) implementasiyaları.

\- \*\*CinemaApp.BLL\*\* — DTO-lar, `MovieService`, `SessionService`, `TicketService`, `ReportService`, `StorageType`, `RepositoryFactory`, `BusinessException` və bütün 16 biznes qaydası (`Q1–Q16`). `DAL` reference-ində `PrivateAssets="all"` istifadə olunub.

\- \*\*CinemaApp.ConsoleUI\*\* — `Spectre.Console` əsaslı interaktiv menyular, 5×8 oturacaq xəritəsi, cədvəllər, gəlir qrafiki və giriş formatı yoxlaması.



\## Necə işə salmaq olar

1\. (İstəyə görə) `sample-data` qovluğundakı 3 `.txt` faylını `Documents\\CinemaApp` qovluğuna köçürün.

2\. Layihə qovluğunda terminal açın və işlədin:

&#x20;  ```bash

&#x20;  dotnet run --project CinemaApp.ConsoleUI

