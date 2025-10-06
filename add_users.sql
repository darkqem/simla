-- Добавляем пользователей в таблицу login
INSERT INTO public.login (login, pass) 
VALUES 
    ('admin', 'admin'),
    ('manager', 'manager'),
    ('mech', 'mech');

-- Проверяем, что пользователи добавлены
SELECT * FROM public.login;
