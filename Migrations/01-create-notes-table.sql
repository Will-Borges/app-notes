use dbnotes;

CREATE TABLE IF NOT EXISTS notes (
  Id         CHAR(36)      NOT NULL,
  Title      VARCHAR(200)  NOT NULL,
  Content    MEDIUMTEXT    NULL,
  Favorite   TINYINT(1)    NOT NULL DEFAULT 0,
  UpdatedAt  DATETIME(6)   NOT NULL,
  PRIMARY KEY (Id),
  INDEX ix_notes_title (Title),
  INDEX ix_notes_favorite (Favorite)
) ENGINE=InnoDB
  DEFAULT CHARSET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;