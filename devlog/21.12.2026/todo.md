# Зроблено сьогодні (21 грудня 2026)

### 1. Application — сценарій входу (SignIn)

- [x] Реалізовано вхід через Email та Phone: команди, валідатори
  й обробники `SignInWithEmail` та `SignInWithPhone`.
- [x] Винесено спільну логіку входу в `SignInFlowCoordinator`
  із контрактом `ISignInFlowCoordinator`.
- [x] Додано обмеження частоти запитів за `RateLimitAction.SignIn`
  до відкриття транзакції та підготовку даних поточного пристрою й IP.
- [x] Розширено `IUserWriteRepository` методами
  `GetByLoginForUpdateAsync` та `GetByIdForUpdateAsync`.
- [x] Завантаження користувача для входу виконується в межах UoW
  з блокуванням запису. Єдиний `now` отримується після завантаження,
  щоб узгодити часову послідовність змін агрегату.
- [x] Успішна перевірка пароля передує перевіркам доступу.
  Неконсистентний результат перевірки пароля для відсутнього
  користувача обробляється винятком.

### 2. Application — сервіс роботи з паролями

- [x] Розширено `PasswordService` контрактом `IUserPasswordAttemptService`.
  Створення пароля та перевірка спроби входу залишаються окремими контрактами.
- [x] Сирий пароль перетворюється на `PlainPassword` через `Parse`.
  Для створення нового пароля використовується `PlainPassword.Create`.
- [x] Для відсутнього користувача виконується `FakeVerifyPassword`;
  для наявного — звичайна перевірка хеша через `IPasswordHasher`.
- [x] Невдала парольна спроба передається агрегату через
  `RecordFailedPasswordAttempt`; повертається доменна помилка або
  прикладна діагностична помилка неправильного пароля.
- [x] Видалено `UserOperationResult` та ручне відстеження `UserChanged`.
  Сервіс повертає `Result`, а необхідні зміни для запису накопичуються
  в `AggregateChanges` агрегату.
- [x] Додано прикладні помилки користувача; діагностичні коди не є
  текстами, які безпосередньо показуватимуться клієнту API.

### 3. Application — спільний сервіс доступу

- [x] Реалізовано `IAccessService<TMarker>`, `IAccessStep<TMarker>`
  та `AccessService<TMarker>` для повторного використання в інших флоу.
- [x] Кроки виконуються синхронно, матеріалізуються й упорядковуються
  за `Priority`. Сервіс зупиняється на першій відмові; відсутність
  зареєстрованих кроків трактується як некоректна конфігурація.
- [x] Реалізовано `DeletionCheck` (Priority 1): відсутність видалення
  дозволяє перейти далі; за наявності видалення остаточний перехід
  делегується `User.TryFinalizeDeletion`.
- [x] До завершення періоду відновлення повертаються отримані доменні
  помилки та `DeletedUserDetails` з `RestoreUntil`. Остаточне видалення
  дає `PermanentlyDeletedUserDetails` і відмову в доступі.
- [x] Неочікуваний `UserNotDeleted` під час фіналізації вже завантаженого
  запису обробляється як порушення консистентності, а повторна
  фіналізація вже остаточно видаленого запису не виконується.
- [x] Реалізовано `BlockCheck` (Priority 2): активна сесія бану
  повертає `BannedUserDetails`; завершення простроченої сесії
  делегується `User.RevokeRestrictionSession`.
- [x] Додано діагностику некоректного часу та неочікуваної невдачі
  завершення бану з ідентифікаторами й кодами помилок.
- [x] Додано `AccessCheckResult<TId>`, `IAccessDetails<TId>`,
  `IUserAccessDetails<TId>` і `NoAccessDetails<TId>` без прив'язки до SignIn.
- [x] Деталі бану містять залишок часу та матеріалізовану проєкцію
  `RestrictionDetails`, а не посилання на доменні сутності обмежень.
- [x] Кроки доступу не виконують прямого запису в репозиторії;
  зміни агрегату зберігає сценарій, який викликає сервіс.

### 4. Application — відповіді, транзакція та створення сесії

- [x] Реалізовано спільну модель `AccessAwareResponse<TId, TSuccess>`
  з двома варіантами: `SuccessResponse` та `DeniedResponse`.
- [x] Додано фабрики `Success` і `Denied` та захист моделі від null,
  порожніх або некоректних колекцій помилок; помилки відмови
  зберігаються у власній read-only колекції.
- [x] Успішні моделі визначаються окремо для кожного сценарію;
  для SignIn створено `SuccessfulLogin<TId>` з ID, роллю та токенами.
- [x] Звичайні помилки повертаються через зовнішній `Result.Failure`.
  Відмова з деталями доступу повертається як `DeniedResponse`
  у зовнішньому `Result.Success`; це не означає успішного входу.
- [x] Додано внутрішню модель `SignInTransactionResult`, що зберігає
  відповідь та завантажений агрегат для післятранзакційної обробки.
- [x] `LoginSuccess` виконується до створення нового refresh-токена,
  щоб домен визначив новий пристрій на підставі попередніх сесій.
- [x] Розширено `ITokenService.CreateUserSession` та `TokenService`
  необов'язковими `IpAddress` і `DeviceInfo`. SignIn передає ті самі
  значення, які використовував `LoginSuccess`; ConfirmRegistration
  зберігає можливість одержати їх із `IUserContext`.
- [x] Додано фабрику `ApplicationInvalidOperationException.UnexpectedResult`
  для неочікуваної відмови створення сесії після `LoginSuccess`.
  Виняток має перервати транзакцію та не допустити часткового запису.
- [x] Централізовано `DispatchAsync` і очищення `AggregateChanges`
  у межах UoW для всіх звичайних результатів наявного користувача,
  включно з невдалим паролем, баном та остаточним видаленням.
- [x] Після завершення UoW окремо логуються Failure, Denied та Success;
  доменні події публікуються після commit. Паролі й токени не логуються.

### 5. Application — обробники змін агрегату та Notification

- [x] Додано контракти `IUserDeletionWriteRepository`,
  `IUserRestrictionWriteRepository` та `IUserRestrictionSessionWriteRepository`.
- [x] Реалізовано спільні обробники змін агрегату:
  - `UpdateUserDeletionHandler`;
  - `UpdateUserRefreshTokenHandler`;
  - `CreateUserRestrictionHandler`;
  - `UpdateUserRestrictionHandler`;
  - `CreateUserRestrictionSessionHandler`;
  - `DeleteUserRestrictionSessionHandler`.
- [x] Разом із наявними `UpdateUserHandler` і `CreateUserRefreshTokenHandler`
  покрито зміни агрегату, досяжні з поточного сценарію входу, включно
  з автоматичним баном, завершенням токенів та прострочених обмежень.
- [x] Реалізовано `UserSignedInFromNewDeviceNotificationHandler`
  і модель `NewDeviceLoginNotificationData`.
- [x] Додано спільні обробники доменних подій:
  - `UserAccountDeletionFinalizedNotificationHandler`;
  - `UserRestrictionSessionCreatedNotificationHandler`;
  - `UserRestrictionSessionCompletedNotificationHandler`.
- [x] Розширено `NotificationType` значеннями `NewDeviceSignIn`,
  `RestrictionSessionCreated`, `RestrictionSessionCompleted`
  та `AccountDeletionFinalized`; додано моделі даних сповіщень.
- [x] Сповіщення формуються з даних доменних подій; очікувані відмови
  надсилання логуються, уже збережений стан не компенсується через них.

### 6. Application — DI, перевірка та документація

- [x] Розширено `AddApplication`: зареєстровано координатор SignIn,
  перевірку пароля, generic-сервіс доступу та обидва кроки для
  `ISignInMarker` із погодженими пріоритетами.
- [x] Проведено статичний огляд сценарію входу, сервісу доступу,
  змінених спільних компонентів та відповідних методів Domain.
- [x] Закрито R01–R04: додано відсутні обробники змін агрегату,
  закріплено інваріанти `AccessAwareResponse`, виправлено категорію
  логера Phone-handler та код `CREDENTIALS_CHANGED`.
- [x] Повторно перевірено виправлення в коміті `94f1cae7`.
- [x] Підготовлено двомовні XML-коментарі для 50 файлів
  (42 нових і 8 раніше задокументованих): 179 нових XML-блоків,
  5 уточнених блоків та 7 двомовних пояснень біля коду.
- [x] Завершено перенесення коментарів за підтвердженням автора.
  Збережено стиль UA/EN із короткими природними переносами рядків.
- [x] Domain та Domain.UnitTests залишено без змін.
- [ ] Виконати або підтвердити локальну збірку та перевірку DI.
- [ ] Запушити коментарі й зафіксувати нову контрольну точку SignIn.