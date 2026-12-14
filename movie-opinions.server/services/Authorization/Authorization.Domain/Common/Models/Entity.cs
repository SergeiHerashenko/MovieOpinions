using Authorization.Domain.Common.Models.Interfaces;

namespace Authorization.Domain.Common.Models
{
    /// <summary>
    /// Базовий клас доменних сутностей.
    /// Ідентичність і рівність сутності визначаються її конкретним типом та ID.
    /// Також накопичує доменні події й зміни агрегату до моменту їх обробки.
    ///
    /// (Base class for domain entities.
    /// An entity's identity and equality are determined by its concrete type and ID.
    /// Also accumulates domain events and aggregate changes until they are processed.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип унікального ідентифікатора сутності.
    ///
    /// (The unique entity identifier type.)
    /// </typeparam>
    public abstract class Entity<TId> : IEquatable<Entity<TId>>, IHasDomainEvents, IHasAggregateChanges
        where TId : notnull
    {
        /// <summary>
        /// Черга доменних фактів, накопичених до публікації або очищення.
        ///
        /// (The queue of domain facts awaiting dispatch or clearing.)
        /// </summary>
        private readonly List<IDomainEvent> _domainEvents = new();

        /// <summary>
        /// Черга змін для збереження стану агрегату.
        ///
        /// (The queue of changes used to persist aggregate state.)
        /// </summary>
        private readonly List<IAggregateChange> _aggregateChanges = new();

        #region Properties
        /// <summary>
        /// Унікальний ідентифікатор сутності.
        ///
        /// (Unique entity identifier.)
        /// </summary>
        public TId Id { get; }

        /// <summary>
        /// Дата та час створення сутності.
        ///
        /// (Entity creation date and time.)
        /// </summary>
        public DateTimeOffset CreatedAt { get; }

        /// <summary>
        /// Накопичені доменні події, що очікують публікації або очищення.
        ///
        /// (Accumulated domain events awaiting dispatch or clearing.)
        /// </summary>
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// Накопичені зміни агрегату, що очікують застосування та очищення.
        ///
        /// (Accumulated aggregate changes awaiting processing and clearing.)
        /// </summary>
        public IReadOnlyList<IAggregateChange> AggregateChanges => _aggregateChanges.AsReadOnly();
        #endregion

        #region Creation
        /// <summary>
        /// Ініціалізує новий екземпляр сутності.
        ///
        /// (Initializes a new instance of the entity.)
        /// </summary>
        /// <param name="id">
        /// Унікальний ідентифікатор сутності.
        ///
        /// (The unique entity identifier.)
        /// </param>
        /// <param name="createdAt">
        /// Дата створення (якщо null — встановлюється поточний UtcNow).
        ///
        /// (Creation date (if null, the current UtcNow is set).)
        /// </param>
        protected Entity(TId id, DateTimeOffset? createdAt = null)
        {
            Id = id;
            CreatedAt = createdAt ?? DateTimeOffset.UtcNow;
        }
        #endregion

        #region Equality
        /// <summary>
        /// Порівнює сутності за однаковим конкретним типом та ідентифікатором.
        ///
        /// (Compares entities by the same concrete type and identifier.)
        /// </summary>
        /// <param name="obj">
        /// Об’єкт для порівняння.
        ///
        /// (The object to compare.)
        /// </param>
        /// <returns>
        /// true, якщо тип та ідентифікатор збігаються; інакше false.
        ///
        /// (true if both the type and identifier match; otherwise false.)
        /// </returns>
        public override bool Equals(object? obj)
        {
            if (obj is null || obj.GetType() != GetType())
            {
                return false;
            }

            var entity = (Entity<TId>)obj;

            return EqualityComparer<TId>.Default.Equals(Id, entity.Id);
        }

        /// <inheritdoc/>
        public bool Equals(Entity<TId>? other)
            => Equals((object?)other);

        /// <summary>
        /// Порівнює два об’єкти на рівність.
        ///
        /// (Compares two objects for equality.)
        /// </summary>
        /// <param name="left">
        /// Лівий операнд.
        ///
        /// (The left operand.)
        /// </param>
        /// <param name="right">
        /// Правий операнд.
        ///
        /// (The right operand.)
        /// </param>
        /// <returns>
        /// true, якщо об’єкти рівні або обидва дорівнюють null; інакше false.
        ///
        /// (true if the objects are equal or both are null; otherwise, false.)
        /// </returns>
        public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
            => object.Equals(left, right);

        /// <summary>
        /// Порівнює два об’єкти на нерівність.
        ///
        /// (Compares two objects for inequality.)
        /// </summary>
        /// <param name="left">
        /// Лівий операнд.
        ///
        /// (The left operand.)
        /// </param>
        /// <param name="right">
        /// Правий операнд.
        ///
        /// (The right operand.)
        /// </param>
        /// <returns>
        /// true, якщо об’єкти нерівні; інакше false.
        ///
        /// (true if the objects are unequal; otherwise, false.)
        /// </returns>
        public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
            => !object.Equals(left, right);

        /// <inheritdoc/>
        public override int GetHashCode()
            => HashCode.Combine(GetType(), Id);
        #endregion

        #region Change Tracking
        /// <summary>
        /// Реєструє нову доменну подію.
        ///
        /// (Registers a new domain event.)
        /// </summary>
        /// <param name="domainEvent">
        /// Екземпляр доменної події.
        ///
        /// (An instance of a domain event.)
        /// </param>
        protected void AddDomainEvent(IDomainEvent domainEvent)
            => _domainEvents.Add(domainEvent);

        /// <summary>
        /// Реєструє зміну агрегату.
        ///
        /// (Registers an aggregate change.)
        /// </summary>
        /// <param name="aggregateChange">
        /// Екземпляр зміни агрегату.
        ///
        /// (Aggregate change instance)
        /// </param>
        protected void AddAggregateChange(IAggregateChange aggregateChange)
            => _aggregateChanges.Add(aggregateChange);

        /// <summary>
        /// Очищає список доменних подій після їх публікації.
        ///
        /// (Clears the list of domain events after dispatch.)
        /// </summary>
        public void ClearDomainEvents()
            => _domainEvents.Clear();

        /// <summary>
        /// Очищає список змін агрегату.
        ///
        /// (Clears the list of aggregate changes.)
        /// </summary>
        public void ClearAggregateChanges()
            => _aggregateChanges.Clear();

        /// <summary>
        /// Видаляє всі накопичені зміни, що відповідають предикату, і додає нову зміну в
        /// кінець черги.
        ///
        /// (Removes every pending change matching the predicate and appends the new
        /// change to the queue.)
        /// </summary>
        /// <remarks>
        /// Згортання визначає викликач. Порядок решти змін зберігається; доменні події не
        /// обробляються. Колбеки та зміна мають бути підготовлені викликачем.
        ///
        /// (The caller defines which changes to coalesce. Other changes retain their
        /// order; domain events are not processed. The caller must supply a valid
        /// predicate and change.)
        /// </remarks>
        /// <param name="aggregateChange">
        /// Нова зміна агрегату для додавання в кінець черги.
        ///
        /// (The new aggregate change to append to the queue.)
        /// </param>
        /// <param name="matches">
        /// Умова відбору накопичених змін, які потрібно видалити перед додаванням нової.
        ///
        /// (The predicate selecting pending changes to remove before appending the new
        /// one.)
        /// </param>
        protected void AddOrReplaceAggregateChange(
            IAggregateChange aggregateChange,
            Predicate<IAggregateChange> matches)
        {
            _aggregateChanges.RemoveAll(matches);
            _aggregateChanges.Add(aggregateChange);
        }
        #endregion
    }
}
