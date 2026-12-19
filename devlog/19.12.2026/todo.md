# Зроблено сьогодні (19 грудня 2026)

### 1. Application — початок переписування

- [x] Розпочато нову реалізацію `Authorization.Application` замість попереднього прикладного шару.
- [x] Сформовано початкову структуру Application: `Abstractions`, `Behaviors`, `Common`, `Contracts`,
  `Features` і `Services`.
- [x] Додано контракти `IUnitOfWork`, `IClock`, `IUserContext` та write-репозиторіїв користувача
  й незавершеної реєстрації.
- [x] Додано типізовані коди прикладних помилок і винятків: `ApplicationErrorCode`,
  `ApplicationExceptionCode` та відповідні каталоги.
- [x] Реалізовано `ApplicationDataInconsistencyException` і `ApplicationInvalidOperationException`
  із діагностичним контекстом; очікувані відмови залишено в `Result`.

### 2. Валідація, Rate Limiting та підготовка пароля

- [x] Реалізовано спільний `ValidationBehavior` для MediatR: окремі контексти валідаторів,
  формування `Result` / `Result<T>` з типізованими кодами помилок та логування відмов.
- [x] Додано `WithDomainErrorCode` і `WithApplicationErrorCode` для прив’язки типізованих кодів
  до правил FluentValidation через `CustomState`.
- [x] Винесено прикладну перевірку обмежень частоти запитів у `IRequestRateLimitService`
  та `RequestRateLimitService`; сервіс сам отримує IP-адресу, створює доменний VO
  і передає дію та ідентифікатор до `IRateLimiter`.
- [x] Додано `IPasswordCreationService` і `PasswordService`, які інкапсулюють підготовку нового пароля:
  `PlainPassword.Create` → `IPasswordHasher.HashPassword` → `Password.Create`.
- [x] У разі невдалої валідації сервіс пароля повертає доменні помилки без хешування.
  Реалізація хешера залишається за зовнішнім шаром.

### 3. Application — початок реєстрації через email і телефон

- [x] Реалізовано `StartRegistrationWithEmailCommand`, валідатор і обробник команди.
- [x] Реалізовано `StartRegistrationWithPhoneCommand`, валідатор і обробник команди.
- [x] Винесено спільні правила пароля, його підтвердження та прийняття умов реєстрації
  в `StartRegistrationValidationExtensions`; використано чинні `PlainPasswordConstraints`.
- [x] Email перевіряється через доменний `Email`; телефон — через `PhoneCountryCode`,
  `PhoneNationalNumber` і `Phone.Create` з перевіркою їхньої комбінації.
- [x] Обидва обробники формують доменний `Login` та використовують спільний
  `IStartRegistrationFlowCoordinator`, не дублюючи сценарій початку реєстрації.
- [x] Додано `StartRegistrationResponse` і `StartRegistrationNextStep`: повертаються актуальний
  `RegistrationFlowToken` та наступний крок `EmailConfirmation` або `SmsConfirmation`.

### 4. Спільний сценарій та транзакційне збереження

- [x] Реалізовано `StartRegistrationFlowCoordinator`: перевірка Rate Limiting, попередня перевірка
  існування користувача за логіном та підготовка пароля до відкриття транзакції.
- [x] Для наявного користувача повертається типізована помилка конфлікту `UserAlreadyExists`;
  очікувані помилки не перетворюються на винятки.
- [x] Незавершена реєстрація завантажується в межах `UnitOfWork` через `GetByLoginForUpdateAsync`;
  час операції отримується після заблокованого читання.
- [x] За відсутності pending-запису використовується `UserPendingRegistration.Create`;
  за наявності — `UserPendingRegistration.Refresh` без дублювання перевірки `IsExpired` в Application.
- [x] Поновлення чинного запису, заміна простроченого новим агрегатом і відмова для недопустимого
  статусу визначаються Domain; координатор перевіряє `Result` і працює саме з поверненим агрегатом.
- [x] Створення, оновлення або заміна передаються на збереження через `AggregateChanges`
  в одній транзакції; доменні події диспетчеризуються після її успішного завершення.

### 5. AggregateChanges, DomainEvents та сповіщення

- [x] Додано `IAggregateChangesDispatcher` і типізовану обгортку `AggregateChangeRequest<TChange>`.
- [x] Реалізовано `CreateUserPendingRegistrationHandler`, `UpdateUserPendingRegistrationHandler`
  та `DeleteUserPendingRegistrationHandler`.
- [x] Для оновлення репозиторій приймає `UserPendingRegistrationUpdated` без дублювання полів
  у проміжному DTO та без повторного завантаження агрегату обробником.
- [x] Обробники змін винесено на спільний рівень `Features/Registration/AggregateChanges`,
  оскільки ними користуватимуться й інші сценарії реєстрації.
- [x] Додано `IDomainEventDispatcher` та `DomainEventNotification<TEvent>` для передавання доменних
  подій до прикладних обробників.
- [x] Додано `INotificationSender`, контракти `NotificationRequest<TId>` і
  `NotificationRequest<TId, TData>`, типи та канали сповіщень.
- [x] Реалізовано `UserPendingRegistrationNotificationHandler`: запит підтвердження формується
  за ідентифікатором актуальної pending-реєстрації та відповідним каналом Email або Phone.
- [x] Очікуваний `Result.Failure` автоматичного надсилання логується й не скасовує збережену
  реєстрацію. Клієнт отримує токен поточного потоку.
- [x] Додано структуроване логування відмов валідації, лімітів, підготовки пароля,
  існування користувача, збереження реєстрації та невдалих відповідей відправника сповіщень;
  сирий пароль і значення flow token не передаються в ці журнали.