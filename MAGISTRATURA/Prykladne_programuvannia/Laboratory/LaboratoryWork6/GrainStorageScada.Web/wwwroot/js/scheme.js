document.addEventListener("DOMContentLoaded", () => {
    const sensors = {
        "grainstorage/1/sensors/temperature": "temperature-value",
        "grainstorage/1/sensors/humidity": "humidity-value",
        "grainstorage/1/sensors/level": "level-value"
    };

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
            const thresholds = await thresholdResponse.json();

            for (const reading of readings) {
                const elementId = sensors[reading.topic];

                if (!elementId) continue;

                const element = document.getElementById(elementId);

                if (element) {
                    const unit = reading.topic === "grainstorage/1/sensors/temperature"
                        ? "°C"
                        : reading.unit;

                    element.textContent =
                        `${reading.value.toFixed(2)} ${unit}`;

                    const max = thresholds[reading.topic];

                    element.style.color =
                        max !== undefined && reading.value > max
                            ? "red"
                            : "white";
                }
            }
        } catch (error) {
            console.error("Помилка отримання показань:", error);
        }
    }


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


            const mechanisms = [
                {
                    topic: "grainstorage/1/actuators/aeration/state",
                    elementId: "aeration-state"
                },
                {
                    topic: "grainstorage/1/actuators/unloading/state",
                    elementId: "unloading-state"
                }
            ];

            for (const mechanism of mechanisms) {
                const actuator = actuators.find(a =>
                    a.topic === mechanism.topic
                );

                const element =
                    document.getElementById(mechanism.elementId);

                if (!element || !actuator) continue;

                element.textContent = actuator.isOn
                    ? "Увімкнено"
                    : "Вимкнено";

                element.style.backgroundColor = "transparent";
                element.style.color = actuator.isOn
                    ? "#50ff8a"
                    : "white";
                element.title = actuator.reason || "Причину перемикання не вказано";

                if (mechanism.elementId === "aeration-state") {
                    element.classList.toggle("fan-running", actuator.isOn);
                }

            }


        } catch (error) {
            console.error("Помилка отримання стану вентилятора:", error);
        }
    }

    updateReadings();
    updateActuators();

    setInterval(updateReadings, 2000);
    setInterval(updateActuators, 2000);
});

