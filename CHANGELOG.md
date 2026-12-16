# Changelog

## v1.4.1

- uninstaller now stops LocalPrintAgent and legacy agent processes before deleting files;
- avoids the Windows restart prompt after uninstall;
- no visual changes from 1.4.0.


## v1.4.0

- stable native Windows controls for the configuration window;
- removed the custom-painted rounded surfaces that caused corner artifacts;
- native window close button;
- installer stops running agent processes automatically instead of asking the user to close applications;
- clearer notice that the agent remains active in the tray;
- current releases remain unsigned; SignPath Foundation application was not approved at this stage.

## v1.3.2

- fixed the close button action;
- close button no longer shares the header drag handler;
- tray exit command renamed to Encerrar agente.


## v1.3.1

- fixed black corners on input panels;
- fixed white square behind the close button;
- ensured controls paint their own surface color.


## v1.3.0

- renamed the project to Local Print Agent;
- generic printer icon and neutral interface;
- API URL is configured per installation instead of hardcoded;
- configuration and token migration from the previous product name;
- updated installer identity and signing artifacts.



## v1.2.2

- fixed the close button background artifact;
- simplified the header, removing decorative glow;
- initial focus moved to the token field;
- agent version 1.2.2.


## v1.2.1

- styled tray menu;
- refined configuration window and application icon;
- agent 1.2.1 build.


## v1.2.0

- modern configuration window with local print agent brand;
- custom multi-size application, tray and installer icon;
- improved startup option and token UX;
- public repository and SignPath signing workflow.

## v1.1.1

- optional startup with Windows controlled by the agent;
- installer no longer forces the startup registry entry;
- persistent device token protected with DPAPI;
- simulation mode writing receipts to `print-output.txt`;
- dedicated print-agent page in the print panel;
- installer and agent signing workflow prepared for SignPath Foundation.

## v1.1.0

- initial public open-source release;
- Windows tray agent;
- RAW ESC/POS printing;
- REST polling and reconnect logic;
- per-device revocable token;
- configuration form and test print;
- Inno Setup installer.
