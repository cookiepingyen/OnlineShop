-- Outbox 資料表：由 DomainEventsToOutboxInterceptor 寫入、OutboxProcessor 讀取處理。
-- 這是技術用資料表，不要加進 efpt.config.json 的 Tables 清單。
CREATE TABLE [dbo].[OutboxMessages] (
    [Id]            UNIQUEIDENTIFIER NOT NULL CONSTRAINT [PK_OutboxMessages] PRIMARY KEY,
    [Type]          NVARCHAR(500)    NOT NULL,
    [Content]       NVARCHAR(MAX)    NOT NULL,
    [OccurredOn]    DATETIME2        NOT NULL,
    [ProcessedOn]   DATETIME2        NULL,
    [Attempts]      INT              NOT NULL CONSTRAINT [DF_OutboxMessages_Attempts] DEFAULT (0),
    [NextAttemptOn] DATETIME2        NULL,
    [LastError]     NVARCHAR(MAX)    NULL
);

-- 只索引尚未處理的事件，處理完的不佔索引空間
CREATE NONCLUSTERED INDEX [IX_OutboxMessages_Pending]
    ON [dbo].[OutboxMessages] ([OccurredOn])
    INCLUDE ([Attempts], [NextAttemptOn])
    WHERE [ProcessedOn] IS NULL;
