% Лабораторна робота №7
% Побудова структурної схеми АСР температури

clear;
clc;

%% 1. Параметри об'єкта

k = 0.666667;
T1 = 1.949257;
T2 = 1.948402;
tau = 0.460484;
T0 = 180;
F0 = 125;

%% 2. Параметри ПІ-регулятора

C1 = 3.371674;
C0 = 1.253135;
Ti = C1/C0;

numObj = k;
denObj = [T1*T2 T1+T2 1];

numPI = [C1 C0];
denPI = [1 0];

%% 3. Створення моделі

model = 'LR7_ASR_PI';

new_system(model);
open_system(model);

set_param(model, ...
    'SolverType','Variable-step', ...
    'Solver','ode45', ...
    'StopTime','60', ...
    'MaxStep','0.01', ...
    'SaveTime','on', ...
    'TimeSaveName','tout');

%% 4. Додавання блоків

add_block('simulink/Sources/Step', ...
    [model '/Setpoint'], ...
    'Time','0','Before','0','After','0', ...
    'Position',[25 70 55 100]);

add_block('simulink/Math Operations/Sum', ...
    [model '/Sum_Error'], ...
    'Inputs','+-', ...
    'Position',[100 67 130 103]);

add_block('simulink/Continuous/Transfer Fcn', ...
    [model '/PI_Controller'], ...
    'Numerator',mat2str(numPI), ...
    'Denominator',mat2str(denPI), ...
    'Position',[175 55 300 115]);

add_block('simulink/Sources/Step', ...
    [model '/Disturbance'], ...
    'Time','0','Before','0','After','15', ...
    'Position',[245 165 275 195]);

add_block('simulink/Math Operations/Sum', ...
    [model '/Sum_Object_Input'], ...
    'Inputs','++', ...
    'Position',[345 67 375 103]);

add_block('simulink/Continuous/Transport Delay', ...
    [model '/Transport_Delay'], ...
    'DelayTime',num2str(tau,10), ...
    'Position',[420 55 510 115]);

add_block('simulink/Continuous/Transfer Fcn', ...
    [model '/Object'], ...
    'Numerator',mat2str(numObj), ...
    'Denominator',mat2str(denObj), ...
    'Position',[555 55 700 115]);

add_block('simulink/Sources/Constant', ...
    [model '/T0_Constant'], ...
    'Value',num2str(T0), ...
    'Position',[560 185 600 215]);

add_block('simulink/Math Operations/Sum', ...
    [model '/Sum_Absolute_T'], ...
    'Inputs','++', ...
    'Position',[715 167 745 203]);

%% 5. Осцилографи

add_block('simulink/Signal Routing/Mux', ...
    [model '/Mux_Temperature'], ...
    'Inputs','2', ...
    'Position',[755 35 760 105]);

add_block('simulink/Sinks/Scope', ...
    [model '/Scope_Temperature'], ...
    'Position',[805 45 850 95]);

add_block('simulink/Signal Routing/Mux', ...
    [model '/Mux_Control'], ...
    'Inputs','2', ...
    'Position',[415 160 420 225]);

add_block('simulink/Sinks/Scope', ...
    [model '/Scope_Control'], ...
    'Position',[460 170 505 220]);

%% 6. Реєстрація сигналів

add_block('simulink/Sinks/To Workspace', ...
    [model '/y_out'], ...
    'VariableName','y_out', ...
    'SaveFormat','Timeseries', ...
    'Position',[805 120 890 150]);

add_block('simulink/Sinks/To Workspace', ...
    [model '/T_abs_out'], ...
    'VariableName','T_abs_out', ...
    'SaveFormat','Timeseries', ...
    'Position',[800 175 890 205]);

add_block('simulink/Sinks/To Workspace', ...
    [model '/u_out'], ...
    'VariableName','u_out', ...
    'SaveFormat','Timeseries', ...
    'Position',[315 245 395 275]);

add_block('simulink/Sinks/To Workspace', ...
    [model '/q_out'], ...
    'VariableName','q_out', ...
    'SaveFormat','Timeseries', ...
    'Position',[430 245 510 275]);

%% 7. З'єднання блоків

add_line(model,'Setpoint/1','Sum_Error/1', ...
    'autorouting','on');

add_line(model,'Sum_Error/1','PI_Controller/1', ...
    'autorouting','on');

add_line(model,'PI_Controller/1','Sum_Object_Input/1', ...
    'autorouting','on');

add_line(model,'Disturbance/1','Sum_Object_Input/2', ...
    'autorouting','on');

add_line(model,'Sum_Object_Input/1','Transport_Delay/1', ...
    'autorouting','on');

add_line(model,'Transport_Delay/1','Object/1', ...
    'autorouting','on');

add_line(model,'Object/1','Sum_Error/2', ...
    'autorouting','on');

add_line(model,'Setpoint/1','Mux_Temperature/1', ...
    'autorouting','on');

add_line(model,'Object/1','Mux_Temperature/2', ...
    'autorouting','on');

add_line(model,'Mux_Temperature/1','Scope_Temperature/1', ...
    'autorouting','on');

add_line(model,'PI_Controller/1','Mux_Control/1', ...
    'autorouting','on');

add_line(model,'Sum_Object_Input/1','Mux_Control/2', ...
    'autorouting','on');

add_line(model,'Mux_Control/1','Scope_Control/1', ...
    'autorouting','on');

add_line(model,'Object/1','Sum_Absolute_T/1', ...
    'autorouting','on');

add_line(model,'T0_Constant/1','Sum_Absolute_T/2', ...
    'autorouting','on');

add_line(model,'Object/1','y_out/1', ...
    'autorouting','on');

add_line(model,'Sum_Absolute_T/1','T_abs_out/1', ...
    'autorouting','on');

add_line(model,'PI_Controller/1','u_out/1', ...
    'autorouting','on');

add_line(model,'Sum_Object_Input/1','q_out/1', ...
    'autorouting','on');

%% 8. Збереження моделі

save_system(model);
open_system(model);
set_param(model,'ZoomFactor','FitSystem');

fprintf('Модель збережено: %s.slx\n',model);

%% 9. Дослідження реакції АСР на збурення

model = 'LR7_ASR_PI';

set_param([model '/Setpoint'],'After','0');
set_param([model '/Disturbance'],'After','15');

simDist = sim(model,'ReturnWorkspaceOutputs','on');

sig = simDist.get('y_out');
tD = sig.Time(:);
yD = sig.Data(:);

[yMax,iMax] = max(yD);
[yMin,iMin] = min(yD);

yStat = mean(yD(round(0.95*numel(yD)):end));
band = 0.05*abs(yMax);

lastOut = find(abs(yD-yStat)>band,1,'last');

if isempty(lastOut)
    tReg = 0;
elseif lastOut < numel(tD)
    tReg = tD(lastOut+1);
else
    tReg = NaN;
end

fprintf('\nРЕАКЦІЯ АСР НА ЗБУРЕННЯ\n');
fprintf('Максимальне відхилення = %.6f °C\n',yMax);
fprintf('Час максимуму = %.4f хв\n',tD(iMax));
fprintf('Мінімальне відхилення = %.6f °C\n',yMin);
fprintf('Час мінімуму = %.4f хв\n',tD(iMin));
fprintf('Межі регулювання = ±%.6f °C\n',band);
fprintf('Час регулювання = %.4f хв\n',tReg);
fprintf('Статична помилка = %.8f °C\n',yStat);

figure;
plot(tD,yD,'LineWidth',1.5);
hold on;

plot(tD,(yStat+band)*ones(size(tD)),'--r');
plot(tD,(yStat-band)*ones(size(tD)),'--r', ...
    'HandleVisibility','off');

grid on;
box on;
xlim([0 30]);

xlabel('Час t, хв');
ylabel('Відхилення температури, °C');
title('Реакція АСР на ступінчасте збурення 15 м³/год');
legend('\DeltaT(t)','Межі ±5 %','Location','best');

hold off;

%% 10. Дослідження реакції АСР на зміну завдання

set_param([model '/Setpoint'],'After','1');
set_param([model '/Disturbance'],'After','0');

simSet = sim(model,'ReturnWorkspaceOutputs','on');

sig = simSet.get('y_out');
tS = sig.Time(:);
yS = sig.Data(:);

[yPeak,iPeak] = max(yS);

over = (yPeak-1)*100;
yStatS = mean(yS(round(0.95*numel(yS)):end));

lastOutS = find(abs(yS-1)>0.05,1,'last');

if isempty(lastOutS)
    tRegS = 0;
elseif lastOutS < numel(tS)
    tRegS = tS(lastOutS+1);
else
    tRegS = NaN;
end

fprintf('\nРЕАКЦІЯ АСР НА ЗМІНУ ЗАВДАННЯ\n');
fprintf('Максимальне відхилення = %.6f °C\n',yPeak);
fprintf('Час максимуму = %.4f хв\n',tS(iPeak));
fprintf('Перерегулювання = %.4f %%\n',over);
fprintf('Час регулювання = %.4f хв\n',tRegS);
fprintf('Усталене відхилення = %.6f °C\n',yStatS);
fprintf('Усталена температура = %.6f °C\n',180+yStatS);

figure;
plot(tS,yS,'LineWidth',1.5);
hold on;

yline(1,'--k');
yline(1.05,'--r');
yline(0.95,'--r','HandleVisibility','off');

grid on;
box on;
xlim([0 25]);

xlabel('Час t, хв');
ylabel('Відхилення температури, °C');
title('Реакція АСР на зміну завдання на 1 °C');
legend('\DeltaT(t)','Завдання','Межі ±5 %', ...
    'Location','best');

hold off;