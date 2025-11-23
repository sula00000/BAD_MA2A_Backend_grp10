DROP DATABASE IF EXISTS BADFoodApp;
CREATE DATABASE BADFoodApp;

SELECT c.adresse, c.telefon, c.cpr
FROM Cook c
ORDER BY cook_id;

SELECT d.navn, d.antal, d.pris, d.[start], d.[slut]
FROM dish d
    JOIN Cook c ON d.cook_id=c.cook_id
WHERE c.navn='Noah';


SELECT d.navn AS dish, od.antal, c.navn AS cook
FROM [Order] o
    JOIN OrderDish od ON o.order_id = od.order_id
    JOIN Dish d ON od.dish_id=d.dish_id
    JOIN Cook c ON d.cook_id = c.cook_id
WHERE o.order_id=1;

SELECT r.adresse, r.tidspunkt, r.[type]
FROM Route r
    JOIN Trip t ON r.trip_id=t.trip_id
WHERE t.trip_id=1;

SELECT AVG(r.stjerner) AS avg_rating, c.navn AS cook
FROM Rating r
    JOIN Cook c ON r.cook_id = c.cook_id
GROUP BY c.navn;

SELECT c.cyclist_id, DATENAME(MONTH, t.[start]) AS Måned,
    CAST(SUM(DATEDIFF(SECOND, t.[start], t.[slut]))/60 AS DECIMAL(10,2)) AS minutter,
    SUM(t.løn) AS total_indtjening
FROM Trip t
    JOIN Cyclist c ON t.cyclist_id = c.cyclist_id
GROUP BY c.cyclist_id, YEAR(t.[start]), DATENAME(MONTH, t.[start])
ORDER BY Måned;

SELECT o.order_id, o.tidspunkt, d.navn AS dish, od.antal, o.total
FROM [Order] o
    JOIN OrderDish od ON o.order_id=od.order_id
    JOIN Dish d on od.dish_id=d.Dish_id
WHERE o.order_id=1;