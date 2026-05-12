-- Удаляем старые тарифы
DELETE FROM Tariffs WHERE Id > 0;
DBCC CHECKIDENT ('Tariffs', RESEED, 0);

-- ========== ИНФОРМАЦИОННЫЕ СИСТЕМЫ (09.02.07) ==========
-- Очная форма, 9 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очная', '9 классов', 3.83, 1, 92000, 92000, 23000, 23000, 23000, 23000, 0.1, 1);

-- Очная форма, 11 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очная', '11 классов', 2.83, 1, 98440, 98440, 24610, 24610, 24610, 24610, 0.1, 1);

-- Очно-заочная форма, 9 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очно-заочная', '9 классов', 4.17, 1, 70000, 70000, 23334, 23333, 23333, 0, 0.1, 1);

-- Очно-заочная форма, 11 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очно-заочная', '11 классов', 3.17, 1, 74900, 74900, 24965, 24970, 24965, 0, 0.1, 1);

-- ========== СТРОИТЕЛЬСТВО (08.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'очная', '9 классов', 3.83, 1, 92000, 92000, 23000, 23000, 23000, 23000, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'очная', '11 классов', 2.83, 1, 98440, 98440, 24610, 24610, 24610, 24610, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'заочная', '9 классов', 3.17, 1, 60000, 60000, 30000, 30000, 0, 0, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'заочная', '11 классов', 2.17, 1, 64200, 64200, 32100, 32100, 0, 0, 0.1, 1);

-- ========== ЭКОНОМИКА (38.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'очная', '9 классов', 2.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'очная', '11 классов', 1.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'заочная', '11 классов', 2.17, 1, 45000, 45000, 22500, 22500, 0, 0, 0.1, 1);

-- ========== ЮРИСПРУДЕНЦИЯ (40.02.04) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'очная', '9 классов', 2.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'очная', '11 классов', 1.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'заочная', '11 классов', 2.17, 1, 45000, 45000, 22500, 22500, 0, 0, 0.1, 1);

-- ========== ПЕДАГОГИЧЕСКОЕ (44.02.01, 44.02.02, 49.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.01', 'Дошкольное образование', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.01', 'Дошкольное образование', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.02', 'Преподавание в начальных классах', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.02', 'Преподавание в начальных классах', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('49.02.01', 'Физическая культура', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('49.02.01', 'Физическая культура', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);-- Удаляем старые тарифы
DELETE FROM Tariffs WHERE Id > 0;
DBCC CHECKIDENT ('Tariffs', RESEED, 0);

-- ========== ИНФОРМАЦИОННЫЕ СИСТЕМЫ (09.02.07) ==========
-- Очная форма, 9 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очная', '9 классов', 3.83, 1, 92000, 92000, 23000, 23000, 23000, 23000, 0.1, 1);

-- Очная форма, 11 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очная', '11 классов', 2.83, 1, 98440, 98440, 24610, 24610, 24610, 24610, 0.1, 1);

-- Очно-заочная форма, 9 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очно-заочная', '9 классов', 4.17, 1, 70000, 70000, 23334, 23333, 23333, 0, 0.1, 1);

-- Очно-заочная форма, 11 классов
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('09.02.07', 'Информационные системы и программирование', 'очно-заочная', '11 классов', 3.17, 1, 74900, 74900, 24965, 24970, 24965, 0, 0.1, 1);

-- ========== СТРОИТЕЛЬСТВО (08.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'очная', '9 классов', 3.83, 1, 92000, 92000, 23000, 23000, 23000, 23000, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'очная', '11 классов', 2.83, 1, 98440, 98440, 24610, 24610, 24610, 24610, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'заочная', '9 классов', 3.17, 1, 60000, 60000, 30000, 30000, 0, 0, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('08.02.01', 'Строительство и эксплуатация зданий и сооружений', 'заочная', '11 классов', 2.17, 1, 64200, 64200, 32100, 32100, 0, 0, 0.1, 1);

-- ========== ЭКОНОМИКА (38.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'очная', '9 классов', 2.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'очная', '11 классов', 1.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('38.02.01', 'Экономика и бухгалтерский учет (по отраслям)', 'заочная', '11 классов', 2.17, 1, 45000, 45000, 22500, 22500, 0, 0, 0.1, 1);

-- ========== ЮРИСПРУДЕНЦИЯ (40.02.04) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'очная', '9 классов', 2.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'очная', '11 классов', 1.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

-- Заочная форма
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('40.02.04', 'Юриспруденция', 'заочная', '11 классов', 2.17, 1, 45000, 45000, 22500, 22500, 0, 0, 0.1, 1);

-- ========== ПЕДАГОГИЧЕСКОЕ (44.02.01, 44.02.02, 49.02.01) ==========
INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.01', 'Дошкольное образование', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.01', 'Дошкольное образование', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.02', 'Преподавание в начальных классах', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('44.02.02', 'Преподавание в начальных классах', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('49.02.01', 'Физическая культура', 'очная', '9 классов', 3.83, 1, 82000, 82000, 20500, 20500, 20500, 20500, 0.1, 1);

INSERT INTO Tariffs (SpecializationCode, SpecializationName, EducationForm, EducationLevel, DurationYears, Semester, SemesterPrice, TotalPrice, PaymentPeriod1, PaymentPeriod2, PaymentPeriod3, PaymentPeriod4, PenaltyPercent, IsActive)
VALUES ('49.02.01', 'Физическая культура', 'очная', '11 классов', 2.83, 1, 87740, 87740, 21935, 21935, 21935, 21935, 0.1, 1);