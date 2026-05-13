-- SensorData 仅保留最近 7 天
-- 执行前建议先备份数据库

BEGIN TRANSACTION;

DELETE FROM SensorData
WHERE RecordTime < DATEADD(DAY, -7, GETDATE());

-- 确认删除数量后再提交
SELECT @@ROWCOUNT AS DeletedRows;

COMMIT TRANSACTION;
