-- 将历史英文报警类型修正为中文
-- 执行前建议先备份数据库

BEGIN TRANSACTION;

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Vibration', '振动')
WHERE AlarmType LIKE 'Vibration%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Temperature', '温度')
WHERE AlarmType LIKE 'Temperature%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Humidity', '湿度')
WHERE AlarmType LIKE 'Humidity%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'WindSpeed', '风速')
WHERE AlarmType LIKE 'WindSpeed%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Pressure', '气压')
WHERE AlarmType LIKE 'Pressure%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'AirPressure', '气压')
WHERE AlarmType LIKE 'AirPressure%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Displacement', '位移')
WHERE AlarmType LIKE 'Displacement%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Strain', '应变')
WHERE AlarmType LIKE 'Strain%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Rainfall', '雨量')
WHERE AlarmType LIKE 'Rainfall%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'TrafficFlow', '交通流量')
WHERE AlarmType LIKE 'TrafficFlow%';

UPDATE AlarmRecord
SET AlarmType = REPLACE(AlarmType, 'Traffic', '交通流量')
WHERE AlarmType LIKE 'Traffic%';

COMMIT TRANSACTION;
