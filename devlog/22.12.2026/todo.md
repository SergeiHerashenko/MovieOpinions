# Зроблено сьогодні (22 грудня 2026)

### 1. Application — документація сценарію виходу (LogOut)

- [x] Завершено оформлення двомовних XML-коментарів для
  `LogOutCommand`, `LogOutCommandValidator` та `LogOutCommandHandler`.
- [x] Уточнено документацію спільних контрактів:
  - `IUserContext.GetUserId` — ідентифікатор автентифікованого користувача;
  - `IUserWriteRepository.GetByIdForUpdateAsync` — актуальний стан агрегату,
    включно з токенами зі статусом Active, строк дії яких сплив;
  - `IUserRefreshTokenWriteRepository.GetByTokenForUpdateAsync` —
    повторна перевірка належності та стану токена, порядок блокувань User → Token.
- [x] Повторно звірено реалізацію LogOut із поточним Domain та наявними
  обробниками `UserRefreshTokenUpdated` і `UserUpdated`.

### 2. Application — сценарій оновлення токенів (RefreshTokens)

- [x] Реалізовано `RefreshTokensCommand`, його валідатор та
  `RefreshTokensCommandHandler` у `Features/Authentication/RefreshTokens`.
- [x] Додано `RefreshTokensResponse<TId>` з ідентифікатором користувача,
  актуальною роллю, новими access- та refresh-токенами.
  Властивості моделі доступні лише для читання.
- [x] Додано контракт `IUserRefreshTokenReadRepository.GetByTokenAsync`
  для попереднього визначення власника refresh-токена.
- [x] Вхідне значення перевіряється валідатором і перетворюється
  через доменний `RefreshToken.Parse`.
- [x] Підключено обмеження частоти запитів для оновлення токенів.
  Ідентифікатор RateLimiter формується через SHA-256, щоб не передавати
  сире секретне значення refresh-токена як ключ обмеження.
- [x] Додано перевірку результату створення `IpAddress`
  і підготовку інформації про пристрій до доменної операції.
- [x] Власник сесії визначається за refresh-токеном без залежності
  від чинного access-токена чи `IUserContext.GetUserId`.
- [x] Повторне читання в межах UoW відбувається в погодженому
  порядку блокувань: User → Token.
- [x] Перевіряється належність токена завантаженому користувачу;
  порушення консистентності обробляється через
  `ApplicationDataInconsistencyException.IdentityMismatch`.
- [x] Єдиний час операції отримується після обох блокувань
  і передається до споживання та створення токенів.
- [x] Споживання старого refresh-токена делеговано
  `User.ConsumeRefreshToken`; нова пара створюється через
  наявний `ITokenService.CreateUserSession`.
- [x] Враховано випадок, коли споживання простроченого токена
  повертає Failure, але переводить його у Expired. Фактичні
  зміни агрегату зберігаються перед поверненням бізнес-помилки.
- [x] Успішне споживання старого та створення нового токена
  записуються атомарно через AggregateChanges у межах одного UoW.
- [x] Неочікувана відмова створення нової сесії після успішного
  споживання обробляється через
  `ApplicationInvalidOperationException.UnexpectedResult`,
  щоб не допустити часткового збереження ротації.
- [x] Повторно використано наявні обробники
  `UserRefreshTokenUpdated`, `UserRefreshTokenCreated` та `UserUpdated`.
  Нові обробники змін і доменних подій не знадобилися.
- [x] Використано наявні прикладні помилки відсутнього користувача
  та refresh-токена; нові каталоги кодів помилок не додаються.
- [x] Додано логування валідації, відсутнього токена й результату
  транзакції без сирих секретних значень у логах.

### 3. Application — документація сценарію RefreshTokens

- [x] Підготовлено 16 двомовних XML-коментарів та 6 двомовних
  пояснень безпосередньо біля коду для п'яти файлів:
  - `IUserRefreshTokenReadRepository.cs`;
  - `RefreshTokensCommand.cs`;
  - `RefreshTokensCommandHandler.cs`;
  - `RefreshTokensCommandValidator.cs`;
  - `RefreshTokensResponse.cs`.
- [x] Задокументовано попередній пошук власника, порядок блокувань,
  обробку простроченого токена, атомарну ротацію та конфіденційність
  значень токенів.