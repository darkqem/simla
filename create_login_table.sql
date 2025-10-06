-- Создание таблицы login
CREATE TABLE IF NOT EXISTS public.login (
    id SERIAL PRIMARY KEY,
    login VARCHAR(50) NOT NULL UNIQUE,
    pass VARCHAR(50) NOT NULL
);

-- Добавление пользователей
INSERT INTO public.login (login, pass) 
VALUES 
    ('admin', 'admin'),
    ('manager', 'manager'),
    ('mech', 'mech')
ON CONFLICT (login) DO NOTHING;

-- Проверка данных
SELECT * FROM public.login;
