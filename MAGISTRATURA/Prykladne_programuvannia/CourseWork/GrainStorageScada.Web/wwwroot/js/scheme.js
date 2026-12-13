document.addEventListener("DOMContentLoaded", () => {

    // MQTT-топіки датчиків
    const sensors = {
        "grainstorage/1/sensors/temperature": "temperature-value",
        "grainstorage/1/sensors/humidity": "humidity-value",
        "grainstorage/1/sensors/level": "level-value",
        "grainstorage/1/sensors/intake-level": "intake-level-value"
    };

    // MQTT-топіки станів виконавчих механізмів
    const equipmentTopics = {
        // Вентилятор аерації
        aeration: "grainstorage/1/actuators/aeration/state",

        // Розвантажувальний транспортер
        unloading: "grainstorage/1/actuators/unloading/state",

        // Засувка розвантаження
        "unloading-gate": "grainstorage/1/actuators/unloading-gate/state",

        // Засувка завантаження
        "loading-gate": "grainstorage/1/actuators/loading-gate/state",

        // Система аспірації
        aspiration: "grainstorage/1/actuators/aspiration/state",

        // Транспортер 2
        "conveyor-2": "grainstorage/1/actuators/conveyor-2/state",

        // Норія
        noria: "grainstorage/1/actuators/noria/state",

        // Завантажувальний транспортер
        "loading-conveyor": "grainstorage/1/actuators/loading-conveyor/state",

        // Дозатор
        "doser": "grainstorage/1/actuators/doser/state",

        // Транспортер 1
        "conveyor-1": "grainstorage/1/actuators/conveyor-1/state"
    };

    let currentActuators = [];

    // Поточний рівень зерна в силосі
    let siloLevel = null;

    // Поточний рівень зерна у приймальному бункері
    let intakeLevel = null;

    // Поточний стан заповнення пилозбірника
    let dustCollectorFull = null;

    // Поточний стан пожежної сигналізації
    let fireAlarmActive = null;

    // Оновлення показань датчиків
    async function updateReadings() {
        try {
            const response = await fetch("/Scheme/Readings");
            const thresholdResponse = await fetch("/Scheme/Thresholds");

            if (response.redirected || thresholdResponse.redirected) {
                window.location.reload();
                return;
            }

            if (!response.ok || !thresholdResponse.ok) {
                throw new Error("Помилка HTTP-запиту");
            }

            const readings = await response.json();
            siloLevel = null;
            intakeLevel = null;
            dustCollectorFull = null;
            fireAlarmActive = null;
            const thresholds = await thresholdResponse.json();

            const connectionStatus =
                document.getElementById("connection-status");

            const indicator =
                document.getElementById("connection-indicator");

            // Індикація наявності зв'язку
            if (connectionStatus) {
                connectionStatus.textContent = "ДАНІ ОТРИМАНО";
                connectionStatus.style.fill = "#4caf80";
            }

            if (indicator) {
                indicator.style.fill = "#4caf80";
                indicator.style.stroke = "#4caf80";
            }

            // Індикація стану трьох пожежних сповіщувачів
            for (let i = 1; i <= 3; i++) {

                const detector = document.getElementById(
                    `fire-detector-${i}`
                );

                const reading = readings.find(r =>
                    r.topic === `grainstorage/1/sensors/fire-detector-${i}`
                );

                if (detector) {
                    const color = reading?.value === 1
                        ? "#d94e4e"
                        : reading?.value === 0
                            ? "#4caf80"
                            : "#909da1";

                    detector.style.stroke = color;
                    detector.querySelector("circle").style.fill = color;
                }
            }

            // Оновлення показань усіх датчиків
            for (const reading of readings) {
                const elementId = sensors[reading.topic];

                // Індикація верхнього та нижнього рівнів зерна
                if (reading.topic === "grainstorage/1/sensors/level") {

                    siloLevel = Number.isFinite(reading.value)
                        ? reading.value
                        : null;

                    // Візуалізація заповнення силосу зерном
                    const grainFill =
                        document.getElementById("silo-grain-fill");

                    if (grainFill) {
                        const level = Math.max(0, Math.min(100, siloLevel ?? 0));
                        const fillHeight = 223 * level / 100;

                        grainFill.setAttribute("height", fillHeight);
                        grainFill.setAttribute("y", 522 - fillHeight);
                    }

                    const upperLamp =
                        document.getElementById("upper-level-lamp");

                    const lowerLamp =
                        document.getElementById("lower-level-lamp");

                    if (upperLamp) {
                        upperLamp.style.fill = reading.value >= 100
                            ? "#4caf80"
                            : "#76838b";
                    }

                    if (lowerLamp) {
                        lowerLamp.style.fill = reading.value <= 0
                            ? "#4caf80"
                            : "#76838b";
                    }
                }

                // Індикація наявності зерна у приймальному бункері
                if (reading.topic === "grainstorage/1/sensors/intake-level") {

                    intakeLevel = reading.value;

                    const intakeLamp =
                        document.querySelector("#light-intake circle");

                    if (intakeLamp) {
                        intakeLamp.style.fill = reading.value > 0
                            ? "#4caf80"
                            : "#77858a";
                    }
                }

                // Індикація заповнення пилозбірника
                if (reading.topic === "grainstorage/1/sensors/dust-full") {

                    dustCollectorFull = reading.value === 1;

                    const dustLamp =
                        document.getElementById("dust-level-lamp");

                    if (dustLamp) {
                        dustLamp.style.fill = reading.value === 1
                            ? "#d94e4e"
                            : "#77858a";
                    }
                }

                // Індикація стану пожежної сигналізації
                if (reading.topic === "grainstorage/1/sensors/fire-alarm") {

                    const fireActive = reading.value === 1;

                    fireAlarmActive = fireActive;

                    const fireLamp =
                        document.getElementById("fire-alarm-lamp");

                    const fireState =
                        document.getElementById("fire-alarm-state");

                    if (fireLamp) {
                        fireLamp.style.fill = fireActive
                            ? "#d94e4e"
                            : "#4caf80";

                        fireLamp.style.stroke = fireActive
                            ? "#d94e4e"
                            : "#4caf80";
                    }

                    if (fireState) {
                        fireState.textContent = fireActive
                            ? "ПОЖЕЖНА ТРИВОГА"
                            : "Норма";

                        fireState.style.fill = fireActive
                            ? "#d94e4e"
                            : "#4caf80";
                    }
                }

                if (!elementId) continue;

                const element = document.getElementById(elementId);

                if (element) {
                    element.textContent = reading.value.toFixed(2);

                    const max = thresholds[reading.topic];

                    element.style.color =
                        max !== undefined && reading.value > max
                            ? "red"
                            : "white";
                }
            }

        } catch (error) {
            const connectionStatus =
                document.getElementById("connection-status");

            const indicator =
                document.getElementById("connection-indicator");

            // Індикація втрати зв'язку
            if (connectionStatus) {
                connectionStatus.textContent = "ЗВ'ЯЗОК ВТРАЧЕНО";
                connectionStatus.style.fill = "#d94e4e";
            }

            if (indicator) {
                indicator.style.fill = "#d94e4e";
                indicator.style.stroke = "#d94e4e";
            }

            // Скидання індикації пожежних сповіщувачів
            for (let i = 1; i <= 3; i++) {

                const detector = document.getElementById(
                    `fire-detector-${i}`
                );

                if (detector) {
                    detector.style.stroke = "#909da1";
                    detector.querySelector("circle").style.fill = "#909da1";
                }
            }

            // Скидання показань при втраті зв'язку
            siloLevel = null;
            intakeLevel = null;
            dustCollectorFull = null;
            fireAlarmActive = null;

            console.error("Помилка отримання показань:", error);
        }

        // Оновлення доступності кнопок керування
        updateControlPanel();
    }

    // Оновлення станів обладнання на мнемосхемі
    async function updateActuators() {
        try {
            const response = await fetch("/Scheme/Actuators");

            if (response.redirected) {
                window.location.reload();
                return;
            }

            if (!response.ok) {
                throw new Error("Помилка HTTP-запиту");
            }

            const actuators = await response.json();

            currentActuators = actuators;

            // Індикація видачі зерна
            const unloadingGate = actuators.find(
                a => a.topic === equipmentTopics["unloading-gate"]
            );

            const unloadingConveyor = actuators.find(
                a => a.topic === equipmentTopics.unloading
            );

            const conveyor2 = actuators.find(
                a => a.topic === equipmentTopics["conveyor-2"]
            );

            // Умови видачі зерна
            const grainDispatch =
                unloadingGate?.isOn === true &&
                unloadingConveyor?.isOn === true &&
                conveyor2?.isOn === true;

            // Умови завантаження зерна в силос
            const grainLoading =
                siloLevel !== null &&
                siloLevel < 100.0 &&
                intakeLevel !== null &&
                intakeLevel > 0.0 &&
                dustCollectorFull === false &&
                fireAlarmActive === false &&
                [
                    "conveyor-1",
                    "doser",
                    "loading-conveyor",
                    "noria",
                    "loading-gate"
                ].every(key => actuators.some(a =>
                    a.topic === equipmentTopics[key] &&
                    a.isOn === true
                ));

            // Умови потоку зерна при розвантаженні
            const grainUnloading =
                grainDispatch &&
                siloLevel !== null &&
                siloLevel > 0.0 &&
                fireAlarmActive === false;

            // Анімація завантаження зерна
            document.getElementById("grain-flow-intake")
                ?.classList.toggle("grain-running", grainLoading);

            document.getElementById("grain-flow-doser-inlet")
                ?.classList.toggle("grain-running", grainLoading);

            document.getElementById("grain-flow-doser-outlet")
                ?.classList.toggle("grain-running", grainLoading);

            document.getElementById("grain-flow-loading")
                ?.classList.toggle("grain-running", grainLoading);

            // Анімація розвантаження зерна
            document.getElementById("grain-flow-unloading-upper")
                ?.classList.toggle("grain-running", grainUnloading);

            document.getElementById("grain-flow-unloading-lower")
                ?.classList.toggle("grain-running", grainUnloading);

            document.getElementById("grain-flow-transfer")
                ?.classList.toggle("grain-running", grainUnloading);

            document.getElementById("grain-flow-dispatch")
                ?.classList.toggle("grain-running", grainUnloading);

            // Індикація видачі зерна на мнемосхемі
            const dispatchLamp =
                document.querySelector("#light-dispatch circle");

            if (dispatchLamp) {
                dispatchLamp.style.fill = grainDispatch
                    ? "#4caf80"
                    : "#77858a";
            }

            // Перелік виконавчих механізмів мнемосхеми
            const mechanisms = [
                // Вентилятор аерації
                {
                    topic: "grainstorage/1/actuators/aeration/state",
                    elementId: "aeration-state"
                },

                // Розвантажувальний транспортер
                {
                    topic: "grainstorage/1/actuators/unloading/state",
                    elementId: "unloading-state"
                },

                // Засувка розвантаження
                {
                    topic: "grainstorage/1/actuators/unloading-gate/state",
                    elementId: "unloading-gate-state"
                },

                // Засувка завантаження
                {
                    topic: "grainstorage/1/actuators/loading-gate/state",
                    elementId: "loading-gate-state"
                },

                // Система аспірації
                {
                    topic: "grainstorage/1/actuators/aspiration/state",
                    elementId: "aspiration-state"
                },

                // Транспортер 2
                {
                    topic: "grainstorage/1/actuators/conveyor-2/state",
                    elementId: "conveyor-2-state"
                },

                // Норія
                {
                    topic: "grainstorage/1/actuators/noria/state",
                    elementId: "noria-state"
                },

                // Завантажувальний транспортер
                {
                    topic: "grainstorage/1/actuators/loading-conveyor/state",
                    elementId: "loading-conveyor-state"
                },

                // Дозатор
                {
                    topic: "grainstorage/1/actuators/doser/state",
                    elementId: "doser-state"
                },

                // Транспортер 1
                {
                    topic: "grainstorage/1/actuators/conveyor-1/state",
                    elementId: "conveyor-1-state"
                }
            ];

            // Оновлення стану кожного механізму
            for (const mechanism of mechanisms) {

                const actuator = actuators.find(a =>
                    a.topic === mechanism.topic
                );

                const element =
                    document.getElementById(mechanism.elementId);

                if (!element || !actuator) continue;

                // Відображення режиму керування обладнанням
                const modeElement = document.getElementById(
                    mechanism.elementId.replace("-state", "-mode")
                );

                if (modeElement) {
                    modeElement.textContent = actuator.autoMode === true
                        ? "Режим: АВТО"
                        : actuator.autoMode === false
                            ? "Режим: РУЧНИЙ"
                            : "Режим: —";
                }

                // Відображення стану та анімація засувок
                if (mechanism.elementId === "unloading-gate-state" ||
                    mechanism.elementId === "loading-gate-state") {

                    const isLoadingGate =
                        mechanism.elementId === "loading-gate-state";

                    const gateId = isLoadingGate
                        ? "loading-gate"
                        : "unloading-gate";

                    // Координати центра обертання засувки
                    const centerX = 750;
                    const centerY = isLoadingGate ? 199 : 553;

                    // Текст поточного стану
                    element.textContent = actuator.isOn
                        ? "Відкрита"
                        : "Закрита";

                    const lamp =
                        document.getElementById(`${gateId}-state-lamp`);

                    const gateHandle =
                        document.getElementById(`${gateId}-handle`);

                    // Індикація стану засувки
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Анімація положення засувки
                    if (gateHandle) {
                        const angle = actuator.isOn ? 0 : 90;

                        gateHandle.setAttribute(
                            "transform",
                            `rotate(${angle} ${centerX} ${centerY})`
                        );

                        gateHandle.style.stroke = actuator.isOn
                            ? "#4caf80"
                            : "#d7dfe0";
                    }

                } else {

                    // Відображення стану іншого обладнання
                    element.textContent = actuator.isOn
                        ? "Увімкнено"
                        : "Вимкнено";
                }

                // Оформлення тексту стану обладнання
                element.style.backgroundColor = "transparent";
                element.style.fill = "#ffffff";

                element.title = actuator.reason ||
                    "Причину перемикання не вказано";

                // Розвантажувальний транспортер
                if (mechanism.elementId === "unloading-state") {

                    const lamp =
                        document.getElementById("unloading-state-lamp");

                    const belt =
                        document.getElementById("unloading-belt");

                    // Індикація стану транспортера
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Анімація стрічки транспортера
                    if (belt) {
                        belt.classList.toggle(
                            "conveyor-running", actuator.isOn);
                    }
                }

                // Транспортер 2
                if (mechanism.elementId === "conveyor-2-state") {

                    const lamp =
                        document.getElementById("conveyor-2-state-lamp");

                    const belt =
                        document.getElementById("conveyor-2-belt");

                    // Індикація стану транспортера 2
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Анімація стрічки транспортера 2
                    if (belt) {
                        belt.classList.toggle(
                            "conveyor-running", actuator.isOn);
                    }
                }

                // Норія
                if (mechanism.elementId === "noria-state") {

                    const buckets =
                        document.getElementById("noria-buckets");

                    const lamp =
                        document.getElementById("noria-state-lamp");

                    // Анімація руху ковшів норії
                    if (buckets) {
                        buckets.classList.toggle(
                            "noria-running", actuator.isOn);
                    }

                    // Індикація стану норії
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }
                }

                // Завантажувальний транспортер
                if (mechanism.elementId === "loading-conveyor-state") {

                    const lamp =
                        document.getElementById("loading-conveyor-state-lamp");

                    const belt =
                        document.getElementById("loading-conveyor-belt");

                    // Індикація стану транспортера
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Анімація руху стрічки транспортера
                    if (belt) {
                        belt.classList.toggle(
                            "conveyor-running", actuator.isOn);
                    }
                }

                // Транспортер 1
                if (mechanism.elementId === "conveyor-1-state") {

                    const lamp =
                        document.getElementById("conveyor-1-state-lamp");

                    const belt =
                        document.getElementById("conveyor-1-belt");

                    // Індикація стану транспортера 1
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Анімація руху стрічки транспортера 1
                    if (belt) {
                        belt.classList.toggle(
                            "conveyor-running", actuator.isOn);
                    }
                }

                // Дозатор
                if (mechanism.elementId === "doser-state") {

                    const lamp =
                        document.getElementById("doser-state-lamp");

                    const gateHandle =
                        document.getElementById("doser-gate-handle");

                    // Відображення поточного стану дозатора
                    element.textContent = actuator.isOn
                        ? "Відкритий"
                        : "Закритий";

                    // Індикація стану дозатора
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Положення засувки дозатора
                    if (gateHandle) {
                        const angle = actuator.isOn ? 0 : 90;

                        gateHandle.setAttribute(
                            "transform",
                            `rotate(${angle} 246 460)`
                        );

                        gateHandle.style.stroke = actuator.isOn
                            ? "#4caf80"
                            : "#d7dfe0";
                    }
                }

                // Система аспірації
                if (mechanism.elementId === "aspiration-state") {

                    const blades =
                        document.getElementById("aspiration-blades");

                    const lamp =
                        document.getElementById("aspiration-state-lamp");

                    // Анімація повітряного потоку
                    const airInlet =
                        document.getElementById("aspiration-air-inlet");

                    const airOutlet =
                        document.getElementById("aspiration-air-outlet");

                    if (airInlet) {
                        airInlet.classList.toggle(
                            "airflow-running", actuator.isOn);
                    }

                    if (airOutlet) {
                        airOutlet.classList.toggle(
                            "airflow-running", actuator.isOn);
                    }

                    // Обертання лопатей вентилятора аспірації
                    if (blades) {
                        blades.classList.toggle(
                            "fan-running", actuator.isOn);
                    }

                    // Індикація стану аспірації
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }
                }

                // Вентилятор аерації
                if (mechanism.elementId === "aeration-state") {

                    const blades =
                        document.getElementById("aeration-blades");

                    // Анімація повітропроводу аерації
                    const aerationAirflow =
                        document.getElementById("aeration-airflow");

                    if (aerationAirflow) {
                        aerationAirflow.classList.toggle(
                            "airflow-running", actuator.isOn);
                    }

                    const lamp =
                        document.getElementById("aeration-state-lamp");

                    const mode =
                        document.getElementById("aeration-mode");

                    // Обертання лопатей вентилятора аерації
                    if (blades) {
                        blades.classList.toggle(
                            "fan-running", actuator.isOn);
                    }

                    // Індикація стану аерації
                    if (lamp) {
                        lamp.style.fill = actuator.isOn
                            ? "#4caf80"
                            : "#909da1";
                    }

                    // Відображення режиму аерації
                    if (mode) {
                        mode.textContent = actuator.autoMode === true
                            ? "Режим: АВТО"
                            : actuator.autoMode === false
                                ? "Режим: РУЧНИЙ"
                                : "Режим: —";
                    }
                }
            }

            updateControlPanel();

        } catch (error) {

            currentActuators = [];

            updateControlPanel();

            console.error(
                "Помилка отримання стану обладнання:", error);
        }
    }

    // Оновлення панелі керування вибраним обладнанням
    function updateControlPanel() {

        // Індикація загального режиму керування
        const btnAllAuto = document.getElementById("btn-all-auto");
        const btnAllManual = document.getElementById("btn-all-manual");

        const allActuators = Object.values(equipmentTopics).map(
            topic => currentActuators.find(a => a.topic === topic)
        );

        const allReady = allActuators.every(
            a => a?.autoMode === true || a?.autoMode === false
        );

        const allAuto = allReady && allActuators.every(
            a => a.autoMode === true
        );

        const allManual = allReady && allActuators.every(
            a => a.autoMode === false
        );

        if (btnAllAuto && btnAllManual) {

            btnAllAuto.classList.toggle("btn-success", allAuto);
            btnAllAuto.classList.toggle("btn-outline-light", !allAuto);

            btnAllManual.classList.toggle("btn-success", allManual);
            btnAllManual.classList.toggle("btn-outline-light", !allManual);

            btnAllAuto.disabled = !allReady || fireAlarmActive !== false;
            btnAllManual.disabled = !allReady || fireAlarmActive !== false;
        }

        const equipment =
            document.getElementById("equipment-select").value;

        const actuator = currentActuators.find(a =>
            a.topic === equipmentTopics[equipment]
        );

        const controlState =
            document.getElementById("control-state");

        const controlMode =
            document.getElementById("control-mode");

        const btnAuto = document.getElementById("btn-auto");
        const btnManual = document.getElementById("btn-manual");
        const btnStart = document.getElementById("btn-start");
        const btnStop = document.getElementById("btn-stop");

        // Визначення режиму керування та типу обладнання
        const isAuto = actuator?.autoMode === true;
        const isManual = actuator?.autoMode === false;

        // Визначення типу засувки
        const isUnloadingGate = equipment === "unloading-gate";
        const isLoadingGate = equipment === "loading-gate";
        const isDoser = equipment === "doser";
        const isConveyor1 = equipment === "conveyor-1";
        const isGate = isUnloadingGate || isLoadingGate || isDoser;

        // Відображення поточного стану обладнання
        if (controlState) {

            if (!actuator) {
                controlState.textContent = "—";

            } else if (isDoser) {
                controlState.textContent = actuator.isOn
                    ? "Відкритий"
                    : "Закритий";

            } else if (isGate) {
                controlState.textContent = actuator.isOn
                    ? "Відкрита"
                    : "Закрита";

            } else {
                controlState.textContent = actuator.isOn
                    ? "Увімкнено"
                    : "Вимкнено";
            }

            controlState.style.color = actuator?.isOn
                ? "#4caf80"
                : "#909da1";
        }

        // Відображення поточного режиму керування
        if (controlMode) {
            controlMode.textContent = isAuto
                ? "АВТО"
                : isManual
                    ? "РУЧНИЙ"
                    : "—";
        }

        // Індикація кнопок вибору режиму
        if (btnAuto && btnManual) {

            btnAuto.classList.toggle("btn-success", isAuto);
            btnAuto.classList.toggle("btn-outline-light", !isAuto);

            btnManual.classList.toggle("btn-success", isManual);
            btnManual.classList.toggle("btn-outline-light", !isManual);

            btnAuto.disabled = !actuator;
            btnManual.disabled = !actuator;
        }

        // Перевірка стану розвантажувального транспортера
        const conveyor = currentActuators.find(
            a => a.topic === equipmentTopics.unloading
        );

        const conveyorRunning = conveyor?.isOn === true;

        // Перевірка стану завантажувального транспортера
        const loadingConveyor = currentActuators.find(
            a => a.topic === equipmentTopics["loading-conveyor"]
        );

        const loadingConveyorRunning =
            loadingConveyor?.isOn === true;

        // Перевірка стану дозатора
        const doser = currentActuators.find(
            a => a.topic === equipmentTopics["doser"]
        );

        const doserOpen = doser?.isOn === true;

        // Перевірка стану системи аспірації
        const aspiration = currentActuators.find(
            a => a.topic === equipmentTopics.aspiration
        );

        // Перевірка стану транспортера 1
        const conveyor1 = currentActuators.find(
            a => a.topic === equipmentTopics["conveyor-1"]
        );

        // Блокування кнопки очищення пилозбірника
        const btnCleanDust =
            document.getElementById("btn-clean-dust");

        // Блокування очищення пилозбірника
        if (btnCleanDust) {
            btnCleanDust.disabled =
                aspiration?.isOn !== false ||
                conveyor1?.isOn !== false ||
                fireAlarmActive !== false;
        }

        // Блокування поповнення приймального бункера
        const btnRefillIntake =
            document.getElementById("btn-refill-intake");

        if (btnRefillIntake) {
            btnRefillIntake.disabled =
                fireAlarmActive !== false;
        }

        // Кнопки керування пожежною сигналізацією
        const btnFireAlarm =
            document.getElementById("btn-fire-alarm");

        const btnFireReset =
            document.getElementById("btn-fire-reset");

        // Блокування повторної активації тривоги
        if (btnFireAlarm) {
            btnFireAlarm.disabled =
                fireAlarmActive !== false;
        }

        // Дозвіл скидання лише активної тривоги
        if (btnFireReset) {
            btnFireReset.disabled =
                fireAlarmActive !== true;
        }

        // Налаштування кнопок керування обладнанням
        if (btnStart && btnStop) {

            btnStart.textContent = isGate ? "ВІДКРИТИ" : "ПУСК";
            btnStop.textContent = isGate ? "ЗАКРИТИ" : "СТОП";

            // Обладнання лінії завантаження
            const isLoadingEquipment = [
                "conveyor-1",
                "doser",
                "loading-conveyor",
                "noria",
                "loading-gate"
            ].includes(equipment);

            // Обладнання лінії розвантаження
            const isUnloadingEquipment = [
                "unloading",
                "unloading-gate",
                "conveyor-2"
            ].includes(equipment);

            // Технологічне блокування пуску та відкриття обладнання
            btnStart.disabled = !isManual ||
                (isLoadingEquipment &&
                    (siloLevel === null || siloLevel >= 100.0)) ||
                (isUnloadingEquipment &&
                    (siloLevel === null || siloLevel <= 0.0)) ||
                (isUnloadingGate && !conveyorRunning) ||
                (isDoser && !loadingConveyorRunning) ||
                (isConveyor1 && (
                    !doserOpen ||
                    intakeLevel === null ||
                    intakeLevel <= 0 ||
                    dustCollectorFull !== false
                ));

            // Блокування ручного керування в режимі АВТО
            btnStop.disabled = !isManual;

            // Блокування керування під час пожежної тривоги
            // або за відсутності даних пожежної сигналізації
            if (fireAlarmActive !== false) {
                btnStart.disabled = true;

                if (btnAuto) {
                    btnAuto.disabled = true;
                }

                if (btnManual) {
                    btnManual.disabled = true;
                }
            }
        }
    }

    // Відправлення команд керування
    async function sendEquipmentCommand(command) {
        try {
            const equipment =
                document.getElementById("equipment-select").value;

            // Адреси надсилання команд керування обладнанням
            const endpoints = {

                // Вентилятор аерації
                aeration: "/Scheme/AerationCommand",

                // Розвантажувальний транспортер
                unloading: "/Scheme/UnloadingCommand",

                // Засувка розвантаження
                "unloading-gate": "/Scheme/UnloadingGateCommand",

                // Засувка завантаження
                "loading-gate": "/Scheme/LoadingGateCommand",

                // Система аспірації
                aspiration: "/Scheme/AspirationCommand",

                // Транспортер 2
                "conveyor-2": "/Scheme/Conveyor2Command",

                // Норія
                noria: "/Scheme/NoriaCommand",

                // Завантажувальний транспортер
                "loading-conveyor": "/Scheme/LoadingConveyorCommand",

                // Дозатор
                "doser": "/Scheme/DoserCommand",

                // Транспортер 1
                "conveyor-1": "/Scheme/Conveyor1Command"
            };

            const endpoint = endpoints[equipment];

            if (!endpoint) {
                throw new Error("Невідоме обладнання");
            }

            // Отримання токена захисту запиту
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            ).value;

            // Надсилання команди до контролера
            const response = await fetch(endpoint, {
                method: "POST",
                body: new URLSearchParams({
                    command: command,
                    __RequestVerificationToken: token
                })
            });

            if (response.redirected || !response.ok) {
                throw new Error("Команду не прийнято");
            }

            await updateActuators();

        } catch (error) {
            console.error("Помилка керування:", error);
            alert("Не вдалося виконати запит керування.");
        }
    }
    // Загальне перемикання режиму керування
    async function sendAllModesCommand(command) {
        try {
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            ).value;

            const response = await fetch("/Scheme/AllModesCommand", {
                method: "POST",
                body: new URLSearchParams({
                    command: command,
                    __RequestVerificationToken: token
                })
            });

            if (response.redirected || !response.ok) {
                throw new Error("Команду не прийнято");
            }

            await updateActuators();

        } catch (error) {
            console.error("Помилка загального керування:", error);
            alert("Не вдалося перемкнути загальний режим.");
        }
    }

    // Кнопка загального автоматичного режиму
    document.getElementById("btn-all-auto")
        ?.addEventListener("click", () => sendAllModesCommand("auto"));

    // Кнопка загального ручного режиму
    document.getElementById("btn-all-manual")
        ?.addEventListener("click", () => sendAllModesCommand("manual"));
    // Поповнення приймального бункера
    document.getElementById("btn-refill-intake")
        .addEventListener("click", async () => {

            try {
                const token = document.querySelector(
                    'input[name="__RequestVerificationToken"]'
                ).value;

                const response = await fetch("/Scheme/IntakeRefillCommand", {
                    method: "POST",
                    body: new URLSearchParams({
                        __RequestVerificationToken: token
                    })
                });

                if (response.redirected || !response.ok) {
                    throw new Error("Команду не прийнято");
                }

                await updateReadings();

            } catch (error) {
                console.error("Помилка поповнення бункера:", error);
                alert("Не вдалося поповнити бункер.");
            }
        });

    // Очищення пилозбірника
    document.getElementById("btn-clean-dust")
        .addEventListener("click", async () => {

            try {
                const token = document.querySelector(
                    'input[name="__RequestVerificationToken"]'
                ).value;

                const response = await fetch("/Scheme/DustCollectorCleanCommand", {
                    method: "POST",
                    body: new URLSearchParams({
                        __RequestVerificationToken: token
                    })
                });

                if (response.redirected || !response.ok) {
                    throw new Error("Команду не прийнято");
                }

                await updateReadings();

            } catch (error) {
                console.error("Помилка очищення пилозбірника:", error);
                alert("Не вдалося надіслати команду очищення.");
            }
        });

    // Керування пожежною сигналізацією
    async function sendFireAlarmCommand(command) {
        try {
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            ).value;

            const response = await fetch("/Scheme/FireAlarmCommand", {
                method: "POST",
                body: new URLSearchParams({
                    command: command,
                    __RequestVerificationToken: token
                })
            });

            if (response.redirected || !response.ok) {
                throw new Error("Команду не прийнято");
            }

            await updateReadings();
            await updateActuators();

        } catch (error) {
            console.error("Помилка пожежної сигналізації:", error);
            alert("Не вдалося надіслати команду.");
        }
    }

    // Кнопка активації пожежної тривоги
    document.getElementById("btn-fire-alarm")
        .addEventListener("click", () => sendFireAlarmCommand("alarm"));

    // Кнопка скидання пожежної тривоги
    document.getElementById("btn-fire-reset")
        .addEventListener("click", () => sendFireAlarmCommand("reset"));

    // Перемикання обладнання
    document.getElementById("equipment-select")
        .addEventListener("change", updateControlPanel);

    // Кнопка автоматичного режиму
    document.getElementById("btn-auto")
        .addEventListener("click", () => sendEquipmentCommand("auto"));

    // Кнопка ручного режиму
    document.getElementById("btn-manual")
        .addEventListener("click", () => sendEquipmentCommand("manual"));

    // Кнопка пуску або відкриття
    document.getElementById("btn-start")
        .addEventListener("click", () => sendEquipmentCommand("on"));

    // Кнопка зупинки або закриття
    document.getElementById("btn-stop")
        .addEventListener("click", () => sendEquipmentCommand("off"));

    // Початкове завантаження даних
    updateControlPanel();
    updateReadings();
    updateActuators();

    // Періодичне оновлення даних кожні 2 секунди
    setInterval(updateReadings, 2000);
    setInterval(updateActuators, 2000);
});