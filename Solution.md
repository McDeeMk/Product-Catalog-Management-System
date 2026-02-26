# Product-Catalog-Management-System
Product Catalog Management System

The solution for both API and UI follow the same principle of grouping related modules together for a better structure.

UI has:

- Configs � stores the config data such as api uri
- core � stores the shared and core objects/classes that are not fixed to a specific feature
- features � stores the specific features in their respectable folders and other related components to that feature.
- models � stores the contract object such as dtos and entity models
- services � stores the api services that handles round trips to the api.

API has:

- ProductCatalog.api which is the controller and also has middleware and customjsonserialization
- ProductCatalog.Core � has models, utilities and interfaces that are shared across all other projects as the core driver.
- infrastructure � has platform/framework specific libraries. i.e in-mememory db module vs entity framework or any other.
- Test � has test cases.

I used this approach as it is clean and easy to find object depending on their usability and scope.

On the API i have used mostly Generics and reflections for unknown data structure and re-usability by other entities in the future.

I have used/referenced LevenshteinDistance for scoring (copy and paste).
With the customjsonserializer the data type was a bit difficult to handle so i have implemented handles for each type based on product model structure.

Trade-offs is reflections as it is heavy when dealing with large datasets but to overcome the specific property names and manipulations it was an easy option and effective.

I also did not implement the filter module as the fuzzy search engine handles all that functionality when it searches through all the columns regardless and with the scoring set to 0.1 for now meaning it can match even with one character so the filter would not be necessary and this will search/filter with any column

UI unit test i attempted Jasmine and issues with Activeroutes which i will continue to research.


https://www.loom.com/share/c4c015bc19664648a5ea03031fef708d
