# Экранные контракты (MAUI MVP)

## Навигационная карта
- InboxList → InboxItemDetail → ProposalReview → PlanList
- InboxList → AddInboxItem (modal)
- PlanList → PlanItemDetail (optional, если нужен редактируемый экран)

## Общие состояния
- Loading (skeleton/spinner)
- Empty (пустой инбокс/план)
- Error (сетевые ошибки, отказ генерации)

## Экран 1: InboxList
**Назначение:** список входящих и быстрый доступ к созданию записи.

**Данные:**
- items: [{ id, raw_text, status, created_at }]

**Действия пользователя:**
- Открыть карточку: tap → InboxItemDetail(id)
- Добавить: tap "Добавить" → AddInboxItem (modal)

**API:**
- GET /api/v1/inbox

**Состояния:**
- Empty: нет карточек
- Error: показать retry

## Экран 2: AddInboxItem (modal)
**Назначение:** создание входящего (текст/голос).

**Данные формы:**
- raw_text (textarea)
- source_type (text | voice)
- transcript_text (если voice)

**Действия пользователя:**
- Сохранить → создаёт inbox item
- Отмена → закрыть модал

**API:**
- POST /api/v1/inbox

**Состояния:**
- Validation: raw_text required
- Error: показать retry

## Экран 3: InboxItemDetail
**Назначение:** просмотр входящего и запуск генерации предложений.

**Данные:**
- inbox item: { id, raw_text, source_type, transcript_text, status, created_at }

**Действия пользователя:**
- Сгенерировать предложения → ProposalReview
- Редактировать текст (optional) → пересоздать предложения

**API:**
- GET /api/v1/inbox/{id}
- POST /api/v1/inbox/{id}/proposals

**Состояния:**
- Если статус new → показываем кнопку "Сгенерировать"
- Если статус proposed → кнопка "Открыть предложения"

## Экран 4: ProposalReview
**Назначение:** подтверждение/редактирование предложений.

**Данные:**
- proposal: { proposal_id, category, steps[], extras, split_suggestion[] }

**UI‑блоки:**
- Категория (select)
- Шаги (editable list, 2–5)
- Выбор следующего шага (radio)
- Дедлайны (date picker или диапазон)
- Extras (email template / checklist)
- Split suggestion (если есть)

**Действия пользователя:**
- Принять → POST /proposals/{id}/confirm
- Отклонить → POST /proposals/{id}/reject
- Разделить → POST /proposals/{id}/split

**API:**
- POST /api/v1/proposals/{id}/confirm
- POST /api/v1/proposals/{id}/reject
- POST /api/v1/proposals/{id}/split

**Состояния:**
- Validation: 2–5 шагов, один is_next
- Error: показать retry

## Экран 5: PlanList
**Назначение:** список шагов плана.

**Данные:**
- plan items: [{ id, title, note, deadline, status }]

**Действия пользователя:**
- Изменить статус (todo/doing/done)
- Открыть деталь (optional)

**API:**
- GET /api/v1/plan
- PATCH /api/v1/plan/{id}

**Состояния:**
- Empty: план пуст
- Error: показать retry

## Экран 6: PlanItemDetail (optional)
**Назначение:** редактировать заметку/дедлайн.

**Данные:**
- plan item detail

**API:**
- PATCH /api/v1/plan/{id}

## Экран 7: VoiceCapture (optional, если не встроить в AddInboxItem)
**Назначение:** запись и транскрипция.

**Данные:**
- audio blob
- transcript_text (editable)

**API:**
- POST /api/v1/inbox (source_type=voice)

## Минимальные ViewModel контракты (MAUI)
- InboxListViewModel: Items, IsLoading, Error
- AddInboxItemViewModel: RawText, SourceType, TranscriptText, SaveCommand
- InboxItemDetailViewModel: Item, GenerateProposalsCommand
- ProposalReviewViewModel: Proposal, ConfirmCommand, RejectCommand, SplitCommand
- PlanListViewModel: Items, UpdateStatusCommand

