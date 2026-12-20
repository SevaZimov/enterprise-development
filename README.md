# CarWash

Автомойка. Зимовец Всеволод Андреевич, группа 6412, вариант 43. Клиент Blazor WebAssembly для заказов, справочников и отчётов.

Нужны .NET 10 SDK и Docker. Запусти `CarWash.AppHost` в Visual Studio или выполни из корня репозитория.

```sh
dotnet run --project CarWash/CarWash.AppHost
```

В Aspire открой адрес ресурса `web`. [Скриншот заказов](CarWash/docs/orders.png)

```sh
dotnet test --solution CarWash/CarWash.slnx
```

Для интеграционных тестов задай `CARWASH_TEST_CONNECTION` для отдельной базы `carwash_test*` и `CARWASH_TEST_RABBITMQ` для тестового брокера.
