# 📝 Экзамен D — **FitnessClub** (Фитнес-клуб)

## Модели

- **Members**: Id, FullName, Phone, Email, JoinedAt, IsActive
- **Trainers**: Id, FullName, Specialization, RatePerHour
- **Sessions**: Id, MemberId (FK), TrainerId (FK), StartAt (timestamptz), DurationMin, Price

## Задания

1. CRUD: **Members**, **Trainers**.
2. Создание тренировки (**Sessions**): цена = `RatePerHour * (DurationMin/60)`.
3. Фильтры по Sessions (все параметры опциональны, комбинируемые):

- trainer_id, date_from, date_to, only_active_members (учитывать только Members.IsActive = true)

4. Реализовать возможность находить участников по совпадению в имени или номере телефона.
5. Пагинация для списков (Members/Trainers/Sessions):
   query-параметры: page (>=1), page_size (1..100)
   сортировка по умолчанию: для Sessions — StartAt DESC
   в ответе вернуть общее количество записей (например, X-Total-Count или поле total в JSON)
6. Swagger: все эндпоинты.

### Подсказка по DDL (сокращённо)

```sql
CREATE TABLE Members(
  Id SERIAL PRIMARY KEY,
  FullName TEXT NOT NULL,
  Phone TEXT, Email TEXT,
  JoinedAt timestamptz NOT NULL DEFAULT now(),
  IsActive boolean NOT NULL DEFAULT true
);
CREATE TABLE Trainers(
  Id SERIAL PRIMARY KEY,
  FullName TEXT NOT NULL,
  Specialization TEXT,
  RatePerHour numeric(10,2) NOT NULL
);
CREATE TABLE Sessions(
  Id SERIAL PRIMARY KEY,
  MemberId int REFERENCES Members(Id),
  TrainerId int REFERENCES Trainers(Id),
  StartAt timestamptz NOT NULL,
  DurationMin int NOT NULL,
  Price numeric(10,2) NOT NULL
);
```
