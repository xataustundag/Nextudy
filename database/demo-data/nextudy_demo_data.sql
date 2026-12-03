-- Nextudy demo data snapshot (fictional accounts only). Generated 2026-12-03 from a freshly reset LocalDemo database.
-- Load AFTER database/schema/nextudy_schema.sql into an EMPTY database. Dates are fixed to the snapshot day;
-- the preferred way to get demo data is ./reset-demo.sh, which re-seeds with dates relative to today.
-- Demo password for all accounts: Demo123! (stored only as ASP.NET Identity PBKDF2 hashes).
--
-- PostgreSQL database dump
--


-- Dumped from database version 17.12
-- Dumped by pg_dump version 17.12

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Data for Name: AspNetUsers; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."AspNetUsers" ("Id", "FullName", "Major", "CreatedAtUtc", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES ('6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Alex Morgan', 'Computer Science', '2026-12-03 17:55:32.10249+00', 'alex@nextudy.demo', 'ALEX@NEXTUDY.DEMO', 'alex@nextudy.demo', 'ALEX@NEXTUDY.DEMO', true, 'AQAAAAIAAYagAAAAEIKo7DqaFp8NTmMSDtJdeB5IOO0Zu9Zlm3TtTb/vdzHn7Fy4WJ/IV/iM7YK61NGDZQ==', 'KJ3SXWUAXB4GUK2BJBTVJGA5XLH7VTES', 'eb2fc797-4a36-4aac-b8fe-060e72410cef', NULL, false, false, NULL, true, 0);
INSERT INTO public."AspNetUsers" ("Id", "FullName", "Major", "CreatedAtUtc", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES ('a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Sarah Wilson', 'Computer Engineering', '2026-12-03 17:55:32.10249+00', 'sarah@nextudy.demo', 'SARAH@NEXTUDY.DEMO', 'sarah@nextudy.demo', 'SARAH@NEXTUDY.DEMO', true, 'AQAAAAIAAYagAAAAEMwjKtiLSLU4Mch7YapACZI1rddSW7uS8W9Q5MVOvav2sC5Ig1yn4gZikhumci8i6A==', 'QETCMRS4LN2226UOFTNIYBVKAPRB6PTH', 'a465510f-d4c6-43a4-9510-456cb41ac6d2', NULL, false, false, NULL, true, 0);
INSERT INTO public."AspNetUsers" ("Id", "FullName", "Major", "CreatedAtUtc", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES ('1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Michael Chen', 'Information Systems', '2026-12-03 17:55:32.10249+00', 'michael@nextudy.demo', 'MICHAEL@NEXTUDY.DEMO', 'michael@nextudy.demo', 'MICHAEL@NEXTUDY.DEMO', true, 'AQAAAAIAAYagAAAAEHkzxUSvg1YUDZ/BwGx1N0R6VYsU7YvetGEvvLAxSFTJvkJ3OKmymMhsj4ZuXCzWdg==', 'Z7VIOF6F5VXUKT6OHXMBZ63AYVMVAG6L', '52b8baec-3bd9-4370-8596-a44cf5cb54e4', NULL, false, false, NULL, true, 0);
INSERT INTO public."AspNetUsers" ("Id", "FullName", "Major", "CreatedAtUtc", "UserName", "NormalizedUserName", "Email", "NormalizedEmail", "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp", "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnd", "LockoutEnabled", "AccessFailedCount") VALUES ('ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Emma Davis', 'Mathematics', '2026-12-03 17:55:32.10249+00', 'emma@nextudy.demo', 'EMMA@NEXTUDY.DEMO', 'emma@nextudy.demo', 'EMMA@NEXTUDY.DEMO', true, 'AQAAAAIAAYagAAAAEA3osXjYOw1aOjFdwXMXk7KCMYTdRVk5QjzCtCRoR5Sd3SJKBic43zmuxDYlK+43Dw==', 'GJJZHGXCRD6M5TXHANYYRE3YC5O4DXKC', '7cd0ac0f-25cb-4e61-9ab9-6b61df00a738', NULL, false, false, NULL, true, 0);


--
-- Data for Name: AcademicTasks; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (1, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Complete Database Systems homework', 'Homework 5: normalization and SQL queries (questions 1-8).', 'Database Systems', '2026-12-04 14:00:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (2, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Prepare for Software Engineering final', 'Review lecture slides 1-14 and the sample exam.', 'Software Engineering', '2026-12-15 14:00:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (3, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Review Data Structures chapters', 'Chapters 7-9: trees, heaps and graphs.', 'Data Structures', '2026-12-03 02:00:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (4, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Submit programming assignment', NULL, 'Programming Languages', '2026-12-02 04:59:00+00', 'High', true, '2026-12-01 22:59:00+00', '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (5, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Prepare group project presentation', 'Slides for the Nextudy demo: architecture, database design and testing.', 'Software Engineering', '2026-12-07 17:00:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (6, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Study for Operating Systems exam', NULL, 'Operating Systems', '2026-12-09 23:00:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (7, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Read Computer Networks chapter 3', NULL, 'Computer Networks', '2026-11-30 01:00:00+00', 'Low', true, '2026-11-29 19:00:00+00', '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (8, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Complete Database Systems homework', NULL, 'Database Systems', '2026-12-06 04:59:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (9, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Study for Operating Systems exam', NULL, 'Operating Systems', '2026-12-08 23:00:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (10, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Review Data Structures chapters', NULL, 'Data Structures', '2026-12-02 01:00:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (11, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Submit programming assignment', NULL, 'Programming Languages', '2026-12-03 04:59:00+00', 'High', true, '2026-12-02 22:59:00+00', '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (12, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Prepare group project presentation', NULL, 'Software Engineering', '2026-12-07 17:00:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (13, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Prepare for Software Engineering final', NULL, 'Software Engineering', '2026-12-15 14:00:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (14, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Submit programming assignment', NULL, 'Programming Languages', '2026-12-05 04:59:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (15, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Review Data Structures chapters', NULL, 'Data Structures', '2026-12-01 01:00:00+00', 'Low', true, '2026-11-30 19:00:00+00', '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (16, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Complete Calculus problem set', NULL, 'Calculus', '2026-12-07 04:59:00+00', 'Medium', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (17, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Study for Computer Networks quiz', NULL, 'Computer Networks', '2026-12-02 14:00:00+00', 'High', false, NULL, '2026-11-25 17:55:32.10249+00', NULL);
INSERT INTO public."AcademicTasks" ("Id", "UserId", "Title", "Description", "Course", "DueDateUtc", "Priority", "IsCompleted", "CompletedAtUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (18, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Prepare group project presentation', NULL, 'Software Engineering', '2026-12-07 17:00:00+00', 'Medium', true, '2026-12-03 15:55:32.10249+00', '2026-11-25 17:55:32.10249+00', NULL);


--
-- Data for Name: AppMetadata; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."AppMetadata" ("Key", "Value", "UpdatedAtUtc") VALUES ('demo-seeded-at-utc', '2026-12-03T17:55:32.1024900Z', '2026-12-03 17:55:32.10249+00');
INSERT INTO public."AppMetadata" ("Key", "Value", "UpdatedAtUtc") VALUES ('environment', 'LocalDemo', '2026-12-03 17:55:32.10249+00');


--
-- Data for Name: AspNetRoles; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: AspNetRoleClaims; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: AspNetUserClaims; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: AspNetUserLogins; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: AspNetUserRoles; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: AspNetUserTokens; Type: TABLE DATA; Schema: public; Owner: -
--



--
-- Data for Name: CalendarEvents; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (1, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Database Systems Midterm', 'Covers ER modelling, relational algebra and SQL.', 'Database Systems', 'Fenn Hall 302', 'Exam', '2026-12-05 18:00:00+00', '2026-12-05 19:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (2, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Software Engineering Final Exam', 'Cumulative final.', 'Software Engineering', 'Washkewicz Hall 112', 'Exam', '2026-12-15 15:00:00+00', '2026-12-15 17:00:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (3, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Operating Systems Exam', NULL, 'Operating Systems', 'Fenn Hall 210', 'Exam', '2026-12-10 19:00:00+00', '2026-12-10 20:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (4, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Programming Assignment 4 due', 'Submit on the course website before midnight.', 'Programming Languages', NULL, 'Assignment', '2026-12-05 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (5, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Computer Networks Lab Report due', NULL, 'Computer Networks', NULL, 'Assignment', '2026-12-09 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (6, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Group project final report due', NULL, 'Software Engineering', NULL, 'Assignment', '2026-12-13 22:00:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (7, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Software Engineering Lecture', NULL, 'Software Engineering', 'Washkewicz Hall 112', 'Class', '2026-12-04 14:30:00+00', '2026-12-04 15:45:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (8, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Meet academic advisor', NULL, NULL, 'Student Success Center', 'Personal', '2026-12-06 16:00:00+00', '2026-12-06 16:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (9, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'Calculus Exam 2', NULL, 'Calculus', 'Rhodes Tower 1101', 'Exam', '2026-11-28 15:00:00+00', '2026-11-28 16:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (10, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Database Systems Midterm', 'Covers ER modelling, relational algebra and SQL.', 'Database Systems', 'Fenn Hall 302', 'Exam', '2026-12-05 18:00:00+00', '2026-12-05 19:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (11, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Software Engineering Final Exam', 'Cumulative final.', 'Software Engineering', 'Washkewicz Hall 112', 'Exam', '2026-12-15 15:00:00+00', '2026-12-15 17:00:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (12, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Operating Systems Exam', NULL, 'Operating Systems', 'Fenn Hall 210', 'Exam', '2026-12-10 19:00:00+00', '2026-12-10 20:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (13, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Programming Assignment 4 due', 'Submit on the course website before midnight.', 'Programming Languages', NULL, 'Assignment', '2026-12-05 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (14, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Computer Networks Lab Report due', NULL, 'Computer Networks', NULL, 'Assignment', '2026-12-09 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (15, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Group project final report due', NULL, 'Software Engineering', NULL, 'Assignment', '2026-12-13 22:00:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (16, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Software Engineering Lecture', NULL, 'Software Engineering', 'Washkewicz Hall 112', 'Class', '2026-12-04 14:30:00+00', '2026-12-04 15:45:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (17, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Meet academic advisor', NULL, NULL, 'Student Success Center', 'Personal', '2026-12-06 16:00:00+00', '2026-12-06 16:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (18, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'Calculus Exam 2', NULL, 'Calculus', 'Rhodes Tower 1101', 'Exam', '2026-11-28 15:00:00+00', '2026-11-28 16:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (19, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Database Systems Midterm', 'Covers ER modelling, relational algebra and SQL.', 'Database Systems', 'Fenn Hall 302', 'Exam', '2026-12-05 18:00:00+00', '2026-12-05 19:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (20, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Software Engineering Final Exam', 'Cumulative final.', 'Software Engineering', 'Washkewicz Hall 112', 'Exam', '2026-12-15 15:00:00+00', '2026-12-15 17:00:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (21, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Operating Systems Exam', NULL, 'Operating Systems', 'Fenn Hall 210', 'Exam', '2026-12-10 19:00:00+00', '2026-12-10 20:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (22, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Programming Assignment 4 due', 'Submit on the course website before midnight.', 'Programming Languages', NULL, 'Assignment', '2026-12-05 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (23, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Computer Networks Lab Report due', NULL, 'Computer Networks', NULL, 'Assignment', '2026-12-09 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (24, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Group project final report due', NULL, 'Software Engineering', NULL, 'Assignment', '2026-12-13 22:00:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (25, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Software Engineering Lecture', NULL, 'Software Engineering', 'Washkewicz Hall 112', 'Class', '2026-12-04 14:30:00+00', '2026-12-04 15:45:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (26, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Meet academic advisor', NULL, NULL, 'Student Success Center', 'Personal', '2026-12-06 16:00:00+00', '2026-12-06 16:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (27, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', 'Calculus Exam 2', NULL, 'Calculus', 'Rhodes Tower 1101', 'Exam', '2026-11-28 15:00:00+00', '2026-11-28 16:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (28, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Database Systems Midterm', 'Covers ER modelling, relational algebra and SQL.', 'Database Systems', 'Fenn Hall 302', 'Exam', '2026-12-05 18:00:00+00', '2026-12-05 19:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (29, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Software Engineering Final Exam', 'Cumulative final.', 'Software Engineering', 'Washkewicz Hall 112', 'Exam', '2026-12-15 15:00:00+00', '2026-12-15 17:00:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (30, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Operating Systems Exam', NULL, 'Operating Systems', 'Fenn Hall 210', 'Exam', '2026-12-10 19:00:00+00', '2026-12-10 20:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (31, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Programming Assignment 4 due', 'Submit on the course website before midnight.', 'Programming Languages', NULL, 'Assignment', '2026-12-05 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (32, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Computer Networks Lab Report due', NULL, 'Computer Networks', NULL, 'Assignment', '2026-12-09 04:59:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (33, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Group project final report due', NULL, 'Software Engineering', NULL, 'Assignment', '2026-12-13 22:00:00+00', NULL, '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (34, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Software Engineering Lecture', NULL, 'Software Engineering', 'Washkewicz Hall 112', 'Class', '2026-12-04 14:30:00+00', '2026-12-04 15:45:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (35, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Meet academic advisor', NULL, NULL, 'Student Success Center', 'Personal', '2026-12-06 16:00:00+00', '2026-12-06 16:30:00+00', '2026-11-24 17:55:32.10249+00', NULL);
INSERT INTO public."CalendarEvents" ("Id", "UserId", "Title", "Description", "Course", "Location", "EventType", "StartTimeUtc", "EndTimeUtc", "CreatedAtUtc", "UpdatedAtUtc") VALUES (36, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', 'Calculus Exam 2', NULL, 'Calculus', 'Rhodes Tower 1101', 'Exam', '2026-11-28 15:00:00+00', '2026-11-28 16:15:00+00', '2026-11-24 17:55:32.10249+00', NULL);


--
-- Data for Name: Notifications; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."Notifications" ("Id", "UserId", "Type", "Title", "Message", "Link", "DedupKey", "IsRead", "ReadAtUtc", "CreatedAtUtc") VALUES (1, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', 'SessionJoined', 'New participant', 'Emma Davis joined "UML & Design Patterns Review".', '/StudySessions/Details/2', 'demo-seed:alex-joined', true, '2026-12-02 21:55:32.10249+00', '2026-12-02 15:55:32.10249+00');
INSERT INTO public."Notifications" ("Id", "UserId", "Type", "Title", "Message", "Link", "DedupKey", "IsRead", "ReadAtUtc", "CreatedAtUtc") VALUES (2, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', 'SessionJoined', 'New participant', 'Alex Morgan joined "SQL Joins & Normalization Practice".', '/StudySessions/Details/3', 'demo-seed:sarah-joined', false, NULL, '2026-12-02 11:55:32.10249+00');


--
-- Data for Name: StudySessions; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (1, 'Final Exam Study Marathon', 'Walk through every lecture topic before the final: requirements, UML, testing and project management.', 'Software Engineering', 'CIS 493', 'CSU Student Center', '2026-12-03 22:00:00+00', '2026-12-04 00:00:00+00', 8, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (2, 'UML & Design Patterns Review', 'Class, sequence and state diagrams plus the Observer, Strategy and Factory patterns. Bring your project diagrams.', 'Software Engineering', 'CIS 493', 'CSU Student Center', '2026-12-04 21:00:00+00', '2026-12-04 23:00:00+00', 6, 'Scheduled', '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (3, 'SQL Joins & Normalization Practice', 'Practice problems on joins, subqueries and 1NF-3NF. Laptops with PostgreSQL recommended.', 'Database Systems', 'CIS 430', 'University Library', '2026-12-05 19:00:00+00', '2026-12-05 21:00:00+00', 5, 'Scheduled', 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (4, 'Trees & Graph Traversal Drill', 'BST operations, BFS/DFS and Dijkstra on the whiteboard. Small group on purpose.', 'Data Structures', 'CIS 265', 'Engineering Building', '2026-12-06 23:00:00+00', '2026-12-07 00:30:00+00', 3, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (5, 'TCP/IP & Subnetting Workshop', 'Subnetting by hand, the TCP handshake and packet tracing exercises.', 'Computer Networks', 'CIS 368', 'Campus Study Room', '2026-12-07 20:00:00+00', '2026-12-07 22:00:00+00', 8, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (6, 'Pipelining & Cache Memory', 'Hazards, forwarding and cache mapping problems from the homework set.', 'Computer Architecture', 'EEC 381', 'Engineering Building', '2026-12-08 15:00:00+00', '2026-12-08 16:30:00+00', 4, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (7, 'Integration Techniques Problem Set', 'Integration by parts, partial fractions and trig substitution. We will split the problem set.', 'Calculus', 'MTH 182', 'University Library', '2026-12-09 18:00:00+00', '2026-12-09 20:00:00+00', 6, 'Scheduled', 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (8, 'Functional Programming Concepts', 'Higher-order functions, recursion and type systems. A meeting link is shared in class.', 'Programming Languages', 'CIS 424', 'Online Study Session', '2026-12-12 00:00:00+00', '2026-12-12 01:30:00+00', 10, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (9, 'Scheduling & Deadlocks Q&A', 'CPU scheduling algorithms and deadlock detection practice.', 'Operating Systems', 'CIS 345', 'Online Study Session', '2026-11-30 22:00:00+00', '2026-11-30 23:30:00+00', 6, 'Scheduled', '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (10, 'ER Diagrams Workshop', 'Turning requirements into ER diagrams and relational schemas.', 'Database Systems', 'CIS 430', 'Campus Study Room', '2026-11-26 16:00:00+00', '2026-11-26 18:00:00+00', 5, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (11, 'Sprint Planning Practice', 'Mock sprint planning for the group project.', 'Software Engineering', 'CIS 493', 'Campus Study Room', '2026-12-05 15:00:00+00', '2026-12-05 16:00:00+00', 6, 'Cancelled', 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (12, 'Software Testing Practice Lab', 'Write unit tests together: equivalence classes, boundary values and test doubles. Bring a laptop.', 'Software Engineering', 'CIS 493', 'Engineering Building', '2026-12-04 23:00:00+00', '2026-12-05 01:00:00+00', 10, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (13, 'SQL Query Clinic', 'Bring the queries you are stuck on. GROUP BY, HAVING, joins and subqueries.', 'Database Systems', 'CIS 430', 'University Library', '2026-12-05 22:00:00+00', '2026-12-05 23:30:00+00', 8, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (14, 'Linked Lists & Stacks Warm-up', 'Gentle review of linked lists, stacks and queues with whiteboard exercises.', 'Data Structures', 'CIS 265', 'CSU Student Center', '2026-12-06 20:00:00+00', '2026-12-06 21:30:00+00', 6, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (15, 'Calculus Exam Prep: Series', 'Convergence tests, power series and Taylor polynomials. Practice problems provided.', 'Calculus', 'MTH 182', 'Campus Study Room', '2026-12-07 21:00:00+00', '2026-12-07 23:00:00+00', 12, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (16, 'Processes & Threads Review', 'Process states, context switching, threads and synchronization with mutexes and semaphores.', 'Operating Systems', 'CIS 345', 'Online Study Session', '2026-12-09 00:00:00+00', '2026-12-09 01:30:00+00', 15, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (17, 'Routing & Switching Q&A', 'Distance-vector vs. link-state routing, VLANs and switching tables.', 'Computer Networks', 'CIS 368', 'Engineering Building', '2026-12-09 19:00:00+00', '2026-12-09 20:30:00+00', 8, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (18, 'Assembly Language Basics', 'MIPS instructions, registers and simple programs step by step.', 'Computer Architecture', 'EEC 381', 'University Library', '2026-12-10 18:00:00+00', '2026-12-10 20:00:00+00', 6, 'Scheduled', '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00', NULL);
INSERT INTO public."StudySessions" ("Id", "Title", "Description", "Subject", "CourseCode", "Location", "StartTimeUtc", "EndTimeUtc", "MaxParticipants", "Status", "OrganizerId", "CreatedAtUtc", "UpdatedAtUtc") VALUES (19, 'Python vs. Java: Language Concepts', 'Compare typing, memory management and scoping rules across languages.', 'Programming Languages', 'CIS 424', 'CSU Student Center', '2026-12-12 22:00:00+00', '2026-12-12 23:30:00+00', 10, 'Scheduled', 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00', NULL);


--
-- Data for Name: SessionParticipants; Type: TABLE DATA; Schema: public; Owner: -
--

INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (1, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (1, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (1, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (2, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (2, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (2, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (3, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (3, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (4, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (4, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (4, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (5, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (6, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (6, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (7, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (7, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (8, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (8, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (8, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (9, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (9, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (9, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (10, '6bd56bd2-9e6c-47ab-a4ca-951f0baefe43', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (10, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (10, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (11, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-11-28 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (11, 'a7393af8-0ae9-48b7-b47b-d3716a72fa4b', '2026-11-23 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (12, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (13, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-02 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (13, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (14, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (15, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (16, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (16, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-02 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (17, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (18, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-01 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (19, '1aa238a8-3b82-4d7c-a162-95ba7dc6b4f5', '2026-12-02 17:55:32.10249+00');
INSERT INTO public."SessionParticipants" ("StudySessionId", "UserId", "JoinedAtUtc") VALUES (19, 'ed14521d-f48f-4f69-9dff-a3c820c687f1', '2026-12-01 17:55:32.10249+00');


--
-- Name: AcademicTasks_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."AcademicTasks_Id_seq"', 18, true);


--
-- Name: AspNetRoleClaims_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."AspNetRoleClaims_Id_seq"', 1, false);


--
-- Name: AspNetUserClaims_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."AspNetUserClaims_Id_seq"', 1, false);


--
-- Name: CalendarEvents_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."CalendarEvents_Id_seq"', 36, true);


--
-- Name: Notifications_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."Notifications_Id_seq"', 2, true);


--
-- Name: StudySessions_Id_seq; Type: SEQUENCE SET; Schema: public; Owner: -
--

SELECT pg_catalog.setval('public."StudySessions_Id_seq"', 19, true);


--
-- PostgreSQL database dump complete
--


