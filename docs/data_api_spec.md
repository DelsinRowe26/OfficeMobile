# Модель данных и API‑контракты (MVP)

## Модель данных (PostgreSQL)

### users
- id (uuid, PK)
- email (text, unique, nullable для MVP)
- created_at (timestamptz)

### inbox_items
- id (uuid, PK)
- user_id (uuid, FK users.id)
- raw_text (text)
- source_type (text: text | voice)
- transcript_text (text, nullable)   -- если voice
- status (text: new | proposed | planned | archived)
- created_at (timestamptz)

### proposals
- id (uuid, PK)
- inbox_item_id (uuid, FK inbox_items.id)
- category (text)
- model_version (text, nullable)
- created_at (timestamptz)

### proposal_steps
- id (uuid, PK)
- proposal_id (uuid, FK proposals.id)
- title (text)
- note (text)
- deadline_type (text: date | this_week | this_month | no_deadline)
- deadline_date (date, nullable)  -- только если deadline_type = date
- is_next (bool)
- sort_order (int)

### proposal_extras
- proposal_id (uuid, PK/FK proposals.id)
- email_template (text, nullable)
- checklist (jsonb, nullable)  -- array of strings

### split_suggestions
- id (uuid, PK)
- proposal_id (uuid, FK proposals.id)
- text (text)
- sort_order (int)

### plan_items
- id (uuid, PK)
- inbox_item_id (uuid, FK inbox_items.id)
- title (text)
- note (text)
- deadline_type (text: date | this_week | this_month | no_deadline)
- deadline_date (date, nullable)
- status (text: todo | doing | done)
- sort_order (int)
- created_at (timestamptz)

### decision_log
- id (uuid, PK)
- inbox_item_id (uuid, FK inbox_items.id)
- proposal_id (uuid, FK proposals.id)
- decision (text: accept | edit | reject | split)
- payload (jsonb)  -- снимок окончательного решения/правок
- created_at (timestamptz)

Примечания:
- Category хранится строкой из списка 6 категорий.
- Extras и split_suggestions заполняются только при необходимости.
- После подтверждения proposals превращаются в plan_items.

## API‑контракты (REST v1)
Базовый префикс: /api/v1

### 1) Создать входящее (инбокс)
POST /inbox
Request:
{
  "raw_text": "string",
  "source_type": "text | voice",
  "transcript_text": "string | null"
}
Response 201:
{
  "id": "uuid",
  "status": "new"
}

### 2) Список инбокса
GET /inbox
Response 200:
[
  {
    "id": "uuid",
    "raw_text": "string",
    "status": "new | proposed | planned",
    "created_at": "ISO"
  }
]

### 3) Получить карточку инбокса
GET /inbox/{id}
Response 200:
{
  "id": "uuid",
  "raw_text": "string",
  "source_type": "text | voice",
  "transcript_text": "string | null",
  "status": "new | proposed | planned",
  "created_at": "ISO"
}

### 4) Сгенерировать предложения
POST /inbox/{id}/proposals
Request:
{
  "user_role": "teacher | student | unknown",
  "today": "YYYY-MM-DD"
}
Response 200:
{
  "proposal_id": "uuid",
  "category": "...",
  "steps": [
    {
      "title": "...",
      "note": "...",
      "deadline": "YYYY-MM-DD | this_week | this_month | no_deadline",
      "is_next": true
    }
  ],
  "extras": {
    "email_template": "string | null",
    "checklist": ["..."]
  },
  "split_suggestion": ["..."]
}

### 5) Подтвердить предложения (создать план)
POST /proposals/{id}/confirm
Request:
{
  "category": "...",
  "steps": [
    {
      "title": "...",
      "note": "...",
      "deadline": "YYYY-MM-DD | this_week | this_month | no_deadline",
      "is_next": true
    }
  ],
  "extras": {
    "email_template": "string | null",
    "checklist": ["..."]
  }
}
Response 200:
{
  "plan_item_ids": ["uuid"]
}

### 6) Отклонить предложения
POST /proposals/{id}/reject
Request:
{
  "reason": "string | null"
}
Response 200:
{
  "status": "rejected"
}

### 7) Принять разделение на карточки
POST /proposals/{id}/split
Request:
{
  "items": ["text1", "text2"]
}
Response 201:
{
  "new_inbox_item_ids": ["uuid"]
}

### 8) План: список
GET /plan
Response 200:
[
  {
    "id": "uuid",
    "title": "...",
    "note": "...",
    "deadline": "YYYY-MM-DD | this_week | this_month | no_deadline",
    "status": "todo | doing | done"
  }
]

### 9) План: обновить статус/дедлайн
PATCH /plan/{id}
Request:
{
  "status": "todo | doing | done",
  "deadline": "YYYY-MM-DD | this_week | this_month | no_deadline"
}
Response 200:
{
  "id": "uuid",
  "status": "todo | doing | done"
}
