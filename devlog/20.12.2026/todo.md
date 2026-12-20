# Зроблено сьогодні (20 грудня 2026)

### 1. Application — повторне надсилання підтвердження реєстрації

- [x] Реалізовано `ResendRegistrationConfirmationCommand`, валідатор,
  обробник, фабрики помилок та відповідь сценарію.
- [x] Додано перевірку flow token і обмеження частоти повторного запиту.
- [x] Додано `IUserPendingRegistrationReadRepository` для читання реєстрації
  зі статусом Active. Строк дії перевіряється окремо через Domain.
- [x] Сповіщення формується за ідентифікатором pending-реєстрації,
  її логіном і відповідним каналом Email або Phone.
- [x] Очікувані помилки надсилання повертаються через `Result`.
  Успішна відповідь містить налаштоване вікно повторного запиту в секундах.
- [x] Розширено `IRequestRateLimitService` методом `GetWindow`.
  Сценарій повторного надсилання не змінює стан агрегату.

### 2. Application — підготовка підтвердження реєстрації

- [x] Реалізовано `ConfirmRegistrationCommand`, валідатор,
  обробник, відповідь і фабрики помилок.
- [x] Розділено підготовку сценарію між `ConfirmRegistrationPreconditions`
  та `ConfirmRegistrationPreparation`.
- [x] Додано `IVerificationSender`, `VerificationRequest` і `VerificationType`
  для перевірки коду за ідентифікатором незавершеної реєстрації.
- [x] Реалізовано `ITokenService` та `TokenService`: підготовка access-токена
  і створення refresh-токена в агрегаті `User`.
- [x] Додано `IUserJwtProvider`, `UserSessionDTO` та `TokenResponse`.
- [x] Підготовлений агрегат користувача й токени передаються далі разом
  із pending-реєстрацією через `ConfirmRegistrationPreparationResult`.
  Локальне збереження не виконується на етапі підготовки.

### 3. Application — транзакційні етапи підтвердження

- [x] Винесено роботу з транзакціями в `ConfirmRegistrationTransactions`:
  `StartProcessingAsync`, `ReturnRegistrationToActiveAsync` та `CompleteAsync`.
- [x] Для кожного переходу pending повторно завантажується з блокуванням
  за flow token; перевіряється відповідність очікуваного ідентифікатора.
- [x] Розширено `ApplicationDataInconsistencyException` типобезпечною
  фабрикою `IdentityMismatch` для діагностики невідповідності ідентифікаторів.
- [x] Перед зовнішніми інтеграціями pending переводиться в Processing.
  Мережеві виклики виконуються поза локальними транзакціями збереження.
- [x] Після успіху інтеграцій користувач, його refresh-токен та видалення
  завершеної pending-реєстрації зберігаються в одній UoW через AggregateChanges.
- [x] Для повернення в Active використовується окремий 10-секундний бюджет.
  Повернення дозволене після підтвердженої компенсації зовнішніх кроків.

### 4. Application — оркестрація та компенсація інтеграцій

- [x] Додано `IOrchestrator<TContext>`, `IOrchestratorStep<TContext>`,
  `Orchestrator<TContext>`, `OrchestrationResult` та `OrchestrationOutcome`.
- [x] Додано `ConfirmRegistrationContext`, `ProfileStep` і `ContactsStep`.
  Реалізовано послідовне виконання кроків за `Order` та компенсацію у зворотному порядку.
- [x] Додано порти `IProfileSender`, `IContactsSender` і контракти
  створення та видалення профілю й контакту.
- [x] Визначено результати оркестрації: `Succeeded`, `FailedAndCompensated`
  та `RecoveryRequired`, окремо зберігаються помилки виконання й компенсації.
- [x] Додано `IntegrationOutcomeUnknownException` для невідомого результату
  зовнішньої операції. Оркестратор не запускає сліпу компенсацію в цьому випадку.
- [x] Розділено бюджети прямого виконання та компенсації: 30 і 15 секунд відповідно.
- [x] Додано перевірку порожньої колекції кроків у конструкторі оркестратора
  через `ApplicationDataInconsistencyException.Empty`.
- [x] Матеріалізовано впорядковані кроки в `IReadOnlyList`; для отримання
  зареєстрованих кроків у конструкторі залишено `IEnumerable` (за підтвердженням автора).
- [x] Додано корельоване логування recovery за етапом, pending ID та User ID.
  `RecoveryRequired` повертається і при невдалій зовнішній компенсації,
  і при невдалому поверненні pending в Active.
- [x] Винятки `CompleteAsync` та `ReturnRegistrationToActiveAsync` логуються
  й передаються вище через `throw;` зі збереженням оригінального StackTrace.

### 5. Application — збереження, доменні події та DI

- [x] Розширено `IUserWriteRepository` і додано `IUserRefreshTokenWriteRepository`.
- [x] Реалізовано `CreateUserHandler`, `UpdateUserHandler`
  та `CreateUserRefreshTokenHandler` для збереження відповідних змін агрегату.
- [x] Додано `UserRegisteredNotificationHandler` і `NotificationType.ConfirmRegistration`.
  Доменні події передаються після успішного commit; очікувана відмова сповіщення логується.
- [x] Додано `DependencyInjection.AddApplication`: реєстрація MediatR, FluentValidation,
  validation pipeline, прикладних сервісів, координатора, транзакційних helper-ів та оркестратора.
- [x] Зареєстровано обидва кроки підтвердження для `ConfirmRegistrationContext`.
- [x] Виправлено пропущені DI-реєстрації `IStartRegistrationFlowCoordinator`,
  `IRequestRateLimitService` та `IPasswordCreationService`.