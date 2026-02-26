# Product-Catalog-Management-System
Product Catalog Management System

have these installed:


Node from https://nodejs.org/en/download/
Git for desktop https://github.com/git-for-windows/git/releases/download/v2.53.0.windows.1/Git-2.53.0-64-bit.exe/

AngularCLI using npm: open CMD as admin and type npm install -g @angular/cli

Once all is ianstalled.


got to git hub with the url https://github.com/McDeeMk/Product-Catalog-Management-System/

On your local directory open CMD and type git clone https://github.com/McDeeMk/Product-Catalog-Management-System.git/

the repo will get downloaded to your local machine.

There is 2 folders one for UI and the other for API

Open the API one with Visual Studio: Catalog.API
Open the UI one with VSCode: Catlog.UI

On the API clean and build the solution and it will auto download the dependencies. Set ProductCatalog.Api as startup project and run.

On the UI open new terminal on vscode and run �npm i� to install all the node_module packages.

Then run ng s -o when the install is complete.

Verify that the API url is the same as the one in the UI config -> environments.ts, if not change it to match yours.

The application should be open now with no data.

Since we using in-memory database, everything need to added from scratch starting with Categories then Products.

N:B when the API stops, all the data will be lost so keep the API running all the time. You can start and stop the UI at anytime.

https://www.loom.com/share/c4c015bc19664648a5ea03031fef708d