# Changelog

## [0.17.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.17.4...ZeroAlloc.Templates-v0.17.5) (2026-12-30)


### Bug Fixes

* describe both templates in the package description ([#745](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/745)) ([2c7f683](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2c7f6838e3c33ed82123e0f4de931303c36c74cb))

## [0.17.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.17.3...ZeroAlloc.Templates-v0.17.4) (2026-12-13)


### Bug Fixes

* **deps:** patch NuGet advisories from the 2026-12-08 .NET release ([b8518a3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b8518a3d5462fbfce2d9572d57aeec3a92d0b78a))

## [0.17.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.17.2...ZeroAlloc.Templates-v0.17.3) (2026-11-23)


### Bug Fixes

* scaffold apps on the 2026-11 majors' SDK 10-compatible patches ([#691](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/691)) ([a95726f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/a95726fb70a98841c849bef01a94b564d6ae247d))

## [0.17.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.17.1...ZeroAlloc.Templates-v0.17.2) (2026-11-12)


### Documentation

* add context7.json to claim the library on Context7 ([#639](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/639)) ([87238b3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/87238b395ca83a4da68542d9444de40371e8b885))

## [0.17.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.17.0...ZeroAlloc.Templates-v0.17.1) (2026-11-05)


### Documentation

* add allocations per request to the readme throughput table ([#624](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/624)) ([0416d46](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/0416d46a6a4ef7b6bbc69cbcba4a9591611ac341))
* **aggregator:** weekly refresh from upstream sources ([#584](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/584)) ([b3b67b8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b3b67b8a28a1fcec91e9905922781c8bfab77b32))
* publish requests per second for both templates in the readme ([#622](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/622)) ([d575a7c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d575a7c9f954d8c4eae9230c1ce208cb99cea2d2))

## [0.17.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.5...ZeroAlloc.Templates-v0.17.0) (2026-10-29)


### ⚠ BREAKING CHANGES

* the --EnableSwagger option is renamed to --EnableOpenApi, with no alias. The SeedDatabase and IncludeDocker options are removed.

### Features

* ship OpenAPI and Scalar behind EnableOpenApi ([#590](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/590)) ([83e2e3e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/83e2e3e7c4bf4b81f882d6652441d2e2cd33ebea))


### Bug Fixes

* ship a .gitignore in both templates ([#589](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/589)) ([5e1d514](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/5e1d5144e46d92c73ba4c198c7ce1c62793e5463))

## [0.16.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.4...ZeroAlloc.Templates-v0.16.5) (2026-10-23)


### Bug Fixes

* align read-scope policies and cover the untested template paths ([#574](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/574)) ([bfcc0f2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/bfcc0f2b7b549351d8ebe39a759e86cf7bcb585c))

## [0.16.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.3...ZeroAlloc.Templates-v0.16.4) (2026-10-22)


### Bug Fixes

* evict one cached order per write and allow a TTL of zero ([bc0992d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/bc0992da1fcb0c364072c135397de494a08c5da0))


### Performance Improvements

* turn on Npgsql auto-prepare and multiplexing by default ([bc0992d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/bc0992da1fcb0c364072c135397de494a08c5da0))


### Documentation

* re-measure template capacity and add the oha capacity harness ([bc0992d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/bc0992da1fcb0c364072c135397de494a08c5da0))

## [0.16.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.2...ZeroAlloc.Templates-v0.16.3) (2026-10-22)


### Bug Fixes

* measure the uncached read pipeline in the template benchmarks ([#566](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/566)) ([7ef7400](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/7ef7400082cdacc79f04c07a94dac71f1f6a48a5))

## [0.16.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.1...ZeroAlloc.Templates-v0.16.2) (2026-10-16)


### Bug Fixes

* bump NBomber to 6.7.1 to clear the MessagePack advisory ([909eb78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/909eb7839e26839fad0ab086ab1b28711289f876))
* pin the templates to the 2026-10-16 releases ([909eb78](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/909eb7839e26839fad0ab086ab1b28711289f876))
* pin the templates to the second 2026-10-16 releases ([#534](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/534)) ([28246a4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/28246a43c4c5df0571166103b3300aab2790ef8a))

## [0.16.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.16.0...ZeroAlloc.Templates-v0.16.1) (2026-10-15)


### Bug Fixes

* pin the templates to the 2026-10-15 releases ([#515](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/515)) ([3957eac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/3957eacb9d79411af5cb17345956d0e7b47679cc))

## [0.16.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.18...ZeroAlloc.Templates-v0.16.0) (2026-10-15)


### Features

* instrument a real interface with ZA.Telemetry in both templates ([#509](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/509)) ([d2fea2a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d2fea2a13827ccfd2082bd399626e62c63d81571)), closes [#503](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/503)
* take za-vertical-slice telemetry from the mediator pipeline ([#512](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/512)) ([523c112](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/523c112fc54ffd5f5361c6a7eadb52ad3c3d8a29)), closes [#511](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/511)


### Documentation

* add a docs index so docs/ renders as the zeroalloc.net site ([#508](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/508)) ([27a9c9a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/27a9c9a5dd03e0d18431ed57a1c710d15c813ad1))
* correct the template READMEs and back their 0 B claims with tests ([#505](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/505)) ([4c826a9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/4c826a9bea7490e9379b6462f7817867d9c455d3))


### Tests

* migrate hand-rolled allocation tests to AllocationGate ([#510](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/510)) ([591d958](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/591d9584fe91e03332a1aea98351ae58694c27c8)), closes [#504](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/504)

## [0.15.18](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.17...ZeroAlloc.Templates-v0.15.18) (2026-10-11)


### Performance Improvements

* cut template hot-path allocations and benchmark the real mediator ([#479](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/479)) ([6b1196f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/6b1196f9261c9bc0a7620074a1ecb8af122a0f48)), closes [#474](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/474)

## [0.15.17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.16...ZeroAlloc.Templates-v0.15.17) (2026-10-11)


### Bug Fixes

* run mediator validation and authorization in scaffolded apps ([#475](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/475)) ([b15cf47](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b15cf47a6532c6157641c9350c401b6cce16d359))

## [0.15.16](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.15...ZeroAlloc.Templates-v0.15.16) (2026-09-27)


### Bug Fixes

* **templates:** bump ZeroAlloc.Serialisation to 2.4.5 and drop stale version notes ([#427](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/427)) ([0a734fe](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/0a734fe00a268dbce76e645b4871722c7b187de7))
* **templates:** move to ZeroAlloc.Validation 2 and drop the separate generator reference ([#423](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/423)) ([df3902e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/df3902e4d568f132cd52ce090a367f8c96557662))

## [0.15.15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.14...ZeroAlloc.Templates-v0.15.15) (2026-09-21)


### Bug Fixes

* **deps:** move to Mediator 5.1.4 so the API starts again ([#383](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/383)) ([ccf837c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/ccf837c584f32a16881dbaab928ecdcafd5d2d06))

## [0.15.14](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.13...ZeroAlloc.Templates-v0.15.14) (2026-09-21)


### Bug Fixes

* **ci:** pin the SDK floor at the .NET 10 GA band, not the newest patch ([#372](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/372)) ([9d98e24](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/9d98e24bd9afe28cf64db90267774b309081cc3f))

## [0.15.13](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.12...ZeroAlloc.Templates-v0.15.13) (2026-09-15)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#319](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/319)) ([21874d6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/21874d6f5fcdc35b49c3baadfca659af97211693))

## [0.15.12](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.11...ZeroAlloc.Templates-v0.15.12) (2026-08-10)


### Bug Fixes

* **template:** grant Benchmarks.Primitives internals access for Mediator v5 ([#296](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/296)) ([a31ed60](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/a31ed602c6f6983c680670161942a64546c96216))

## [0.15.11](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.10...ZeroAlloc.Templates-v0.15.11) (2026-08-10)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#291](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/291)) ([706f861](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/706f8611cf96f128fcbaeabee1575510216e06e8))

## [0.15.10](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.9...ZeroAlloc.Templates-v0.15.10) (2026-08-07)


### Tests

* **za-clean:** correct the denominator, JWT is ~4% not ~31% ([#283](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/283)) ([ee249e8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/ee249e874b8f16efc12fb831d889015976e89b2d))
* **za-clean:** measure JWT validation cost ([#171](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/171)) ([#281](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/281)) ([49eac1c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/49eac1c79d930e1106dc0d6967b495b5be0d9d61))

## [0.15.9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.8...ZeroAlloc.Templates-v0.15.9) (2026-08-04)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#271](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/271)) ([94c0749](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/94c074912886b9ed4336b5598a1217f069988131))

## [0.15.8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.7...ZeroAlloc.Templates-v0.15.8) (2026-07-27)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#263](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/263)) ([c368cc5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/c368cc515a0d17ec22c71ec2e1992c60b0af5051))

## [0.15.7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.6...ZeroAlloc.Templates-v0.15.7) (2026-07-21)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#253](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/253)) ([02c9e0a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/02c9e0ac1c64e051c4c8e6e27b09b4415c6a00cf))

## [0.15.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.5...ZeroAlloc.Templates-v0.15.6) (2026-07-13)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#242](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/242)) ([514f3ac](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/514f3ac1d397aaffb89a3031c1267305299e0486))

## [0.15.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.4...ZeroAlloc.Templates-v0.15.5) (2026-07-08)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#237](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/237)) ([0380f89](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/0380f892d45a4a3442e9ec5916b9db04c098c21c))

## [0.15.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.3...ZeroAlloc.Templates-v0.15.4) (2026-06-30)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#234](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/234)) ([2649cf6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2649cf6883a6e1e8a9a2cd211fdf8a872d23680b))

## [0.15.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.2...ZeroAlloc.Templates-v0.15.3) (2026-06-24)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#221](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/221)) ([00538ad](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/00538ad7db66bbc5af95ee15c9b6fe08ee1350f7))

## [0.15.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.1...ZeroAlloc.Templates-v0.15.2) (2026-06-22)


### Bug Fixes

* **deps:** pin SQLitePCLRaw.lib.e_sqlite3 to 3.50.3 (CVE-2025-6965) ([#219](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/219)) ([edb2636](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/edb2636b75af3d2ed1fce35eaaa70cd77c42d078))

## [0.15.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.15.0...ZeroAlloc.Templates-v0.15.1) (2026-06-16)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#213](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/213)) ([2cc9eaa](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2cc9eaaafb5e8c01a4bd791cff2ff30f9f033567))

## [0.15.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.14.2...ZeroAlloc.Templates-v0.15.0) (2026-06-10)


### Features

* **templates:** output caching for GET-by-id endpoints ([#197](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/197)) ([b48e500](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b48e500919fcbcac52d5bcdd733085e7e4ba60e2))


### Bug Fixes

* **tests:** use UseSetting for MyAppFactory config overrides ([#198](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/198)) ([f5cd83c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f5cd83c5cc3a5b3b4d9633ffae1dc15637131f32))


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#194](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/194)) ([6f0afd0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/6f0afd0d612cddf0d521f08f31a89bd51b994af1))

## [0.14.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.14.1...ZeroAlloc.Templates-v0.14.2) (2026-06-08)


### Documentation

* **bench:** decoupled-generator capacity recipe + framing ([#191](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/191)) ([74b3ef5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/74b3ef5c9d0424c1ef2bca24ab62fc7645efc4b9))

## [0.14.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.14.0...ZeroAlloc.Templates-v0.14.1) (2026-06-05)


### Documentation

* **bench:** NBomber rate-sweep — actual SUT ceiling on i9-12900HK ([#187](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/187)) ([4c02671](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/4c0267156ab2421fb3b5838621999de5b05f2bb1))

## [0.14.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.13.3...ZeroAlloc.Templates-v0.14.0) (2026-06-04)


### Features

* **za-clean:** introduce OrderReadModel for GET /orders/{id} ([#185](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/185)) ([65334bd](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/65334bda8c3b16f2a0c244b79888a595a94eaafc))

## [0.13.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.13.2...ZeroAlloc.Templates-v0.13.3) (2026-06-04)


### Performance Improvements

* **authorization:** reduce ClaimsPrincipalSecurityContext per-request allocations across both templates ([#183](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/183)) ([23975d8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/23975d8df3ac4fc48a28583319867ede016bcec9))

## [0.13.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.13.1...ZeroAlloc.Templates-v0.13.2) (2026-06-03)


### Tests

* **za-clean:** MoneyConverter symmetry tests (5 cells from vs) ([#180](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/180)) ([1f6bc03](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/1f6bc034918930473d3b7727fe37d50c93b2f05d))

## [0.13.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.13.0...ZeroAlloc.Templates-v0.13.1) (2026-06-03)


### Code Refactoring

* **za-clean:** immutable Order aggregate — remove persistence leak (closes [#166](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/166)) ([#178](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/178)) ([aa8eb69](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/aa8eb693059d05ec38803e177a6629ca5d102366))

## [0.13.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.12.1...ZeroAlloc.Templates-v0.13.0) (2026-06-03)


### Features

* **za-clean:** read-path BDN allocation benchmark + narrow zero-alloc claim (closes [#164](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/164)) ([#176](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/176)) ([f7f5f89](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f7f5f894be5073ae95848d345738ff0a6cb45f78))

## [0.12.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.12.0...ZeroAlloc.Templates-v0.12.1) (2026-06-03)


### Bug Fixes

* **za-clean:** adopt ZA.ORM v1.5 transaction parameter - close non-atomic Order write (closes [#162](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/162)) ([#174](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/174)) ([cb056fe](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/cb056fe2bf950d447202bd0dd6642c7c958dde14))

## [0.12.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.11.0...ZeroAlloc.Templates-v0.12.0) (2026-06-03)


### Features

* **vs:** adopt Money VO + MoneyConverter to close provider divergence (closes [#163](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/163)) ([#168](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/168)) ([8a7edd9](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/8a7edd96085a017823fd7239ca1c2d6f4f5710b6))

## [0.11.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.10.0...ZeroAlloc.Templates-v0.11.0) (2026-06-02)


### Features

* **za-vertical-slice:** enable AOT publish — hand-list handlers + endpoints (closes B5) ([#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/161)) ([e5fa262](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/e5fa262035327210fb75726559502a1665d7ac53))


### Documentation

* **backlog:** close B5 — AOT-ify za-vertical-slice shipped ([#161](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/161)) ([14d54e4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/14d54e4a88cc05faa74ddc012b175e0bbf5eb6a5))
* **za-clean:** correct stale 'EF Core + Infrastructure composition' Program.cs comment ([#159](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/159)) ([01130e4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/01130e40bc11c76d1e8b89e6a2352d6f6c3a9dd3))
* **za-clean:** re-measure AOT headline numbers post-swap (.NET 10.0.8) ([ed9277b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/ed9277b1b337cc2640c464b4908ec9f915f293f9))
* **za-vertical-slice:** update AOT headline numbers with measured values post-B5 ([c489829](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/c489829e1eb9e5bc28ea8b234a98e270e82a3b6a))

## [0.10.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.9.3...ZeroAlloc.Templates-v0.10.0) (2026-06-02)


### Features

* **templates:** adopt ZeroAlloc.ORM 1.2.0 + drop two workaround patches ([#155](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/155)) ([3c71f17](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/3c71f17ad03e29b38dc2719ad3755e9c2b82a5af))

## [0.9.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.9.2...ZeroAlloc.Templates-v0.9.3) (2026-06-02)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#151](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/151)) ([b7e9593](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b7e959368e1df7d9dfbebf43b06ff162a3b61c85))

## [0.9.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.9.1...ZeroAlloc.Templates-v0.9.2) (2026-05-31)


### Documentation

* **design:** commit ZeroAlloc.ORM v1.0 design + working backlog ([#149](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/149)) ([9ba3ef3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/9ba3ef3790d4c13b2a3033653f60167183239ddf))

## [0.9.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.9.0...ZeroAlloc.Templates-v0.9.1) (2026-05-30)


### Performance Improvements

* **telemetry:** gate console exporter to Development, OTLP + sampler under load ([#145](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/145)) ([4a2cf22](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/4a2cf2210608e0d7ec372d2e2847ccfeee7ae850))


### Documentation

* **backlog:** add B5 — AOT-ify za-vertical-slice ([#146](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/146)) ([7b53b20](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/7b53b209518290d16c3f0718864b52127461a7d5))

## [0.9.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.8.1...ZeroAlloc.Templates-v0.9.0) (2026-05-29)


### Features

* **za-clean:** postgres mirror + cross-template SchemaStrategy sync ([#143](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/143)) ([c7dd442](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/c7dd4422db190c2606e8102b704fa615e90796ff))
* **za-vertical-slice/bench:** postgres bench profile (B2) ([#140](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/140)) ([34c82ad](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/34c82adc492ded299129cfa4643cb257022746e5))


### Documentation

* **za-clean:** fill in B3 Postgres numbers + refresh BDN table ([#144](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/144)) ([d05d238](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d05d238239d044aff703f2b027c22ab887c2dd36))

## [0.8.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.8.0...ZeroAlloc.Templates-v0.8.1) (2026-05-28)


### Bug Fixes

* **za-vertical-slice/bench:** drop EnsureCreated, let MigrateAsync own schema ([#139](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/139)) ([883346c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/883346ca63e1d11c1b8e8ac23e782e63378a704c))


### Documentation

* refresh BDN numbers from CI + file backlog B1/B2 ([#133](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/133)) ([af51102](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/af511021387d1a501c70779fd63d216219b03f28))

## [0.8.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.7.1...ZeroAlloc.Templates-v0.8.0) (2026-05-28)


### Features

* migrate template request/DTO types to typed IDs (2.3.1 foundation) ([#128](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/128)) ([7569f09](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/7569f098ac863861f900885adb06454eb7848e4e))

## [0.7.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.7.0...ZeroAlloc.Templates-v0.7.1) (2026-05-27)


### Miscellaneous

* trigger 0.7.1 release for readonly record struct migration ([9c366a2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/9c366a2e5806dd5fcd94c2a5d8864b451a8881c6))

## [0.7.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.6.1...ZeroAlloc.Templates-v0.7.0) (2026-05-27)


### Features

* za-vertical-slice template (Templates 0.4.0) ([#117](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/117)) ([6ec9867](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/6ec98676b63e12ea5951c2999c276bdb1107332f))

## [0.6.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.6.0...ZeroAlloc.Templates-v0.6.1) (2026-05-26)


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#114](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/114)) ([2ef38ca](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2ef38cac7175069ff9d4f16fd928befe788207ce))

## [0.6.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.5.0...ZeroAlloc.Templates-v0.6.0) (2026-05-18)


### Features

* **ci:** add real-run smoke gate for jit /orders path ([#93](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/93)) ([7d6005e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/7d6005e3e1e72885eead36896936a04ae2b15b14))

## [0.5.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.4.1...ZeroAlloc.Templates-v0.5.0) (2026-05-18)


### Features

* **ci:** add weekly aggregator refresh workflow ([#89](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/89)) ([1900f6c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/1900f6c31a5ed888ef1bb9024d9fa2de9fd5d17d))


### Documentation

* **aggregator:** weekly refresh from upstream sources ([#90](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/90)) ([45a3771](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/45a37714f0a665d9cf890be6286853dcd08f7b0e))
* **template:** refresh validation section — generator nupkg already shipped ([#85](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/85)) ([b21c63e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b21c63e302899b23d6b9248de79dc4a411bcfebb))

## [0.4.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.4.0...ZeroAlloc.Templates-v0.4.1) (2026-05-14)


### Documentation

* **aggregator:** wire Scheduling, Outbox, EventSourcing comparison blocks ([#77](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/77)) ([fcd5cf1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/fcd5cf10a5b0b18cfaf69c15c5f2257bfb6e6597))

## [0.4.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.6...ZeroAlloc.Templates-v0.4.0) (2026-05-13)


### Features

* **template:** drop NotEmpty collection workaround now that ZA.Validation 1.3.0 supports it ([#74](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/74)) ([f523218](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f52321856edda811f5cc6af01f22bdb64954b965))
* **template:** enforce [Authorize] on mediator handlers via ZA.Mediator.Authorization ([#76](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/76)) ([d403e3a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d403e3a4ffe63fdce8973aec4093bcce997c59f2))
* **template:** use [Validate] attributes instead of hand-rolled validator ([#70](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/70)) ([1aa4ce8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/1aa4ce8c0ddb6766a0a29e15dddfcf0997ae4a77))

## [0.3.6](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.5...ZeroAlloc.Templates-v0.3.6) (2026-05-13)


### Documentation

* **comparisons:** add CACHE + TELEMETRY live sources — first tier-2 pair ([#66](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/66)) ([f0cb6c1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f0cb6c1f6eb7cb379a37a0e023ce90061a0d82ba))
* **comparisons:** add NOTIFY live source ([#68](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/68)) ([46e631c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/46e631cb9cefc03ad2ce9cf6551a10f53ebf1a09))

## [0.3.5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.4...ZeroAlloc.Templates-v0.3.5) (2026-05-13)


### Documentation

* **comparisons:** add REST + SERIALISATION live sources ([#60](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/60)) ([904575f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/904575fc8ae96b87320009786d770b521d93fa22))

## [0.3.4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.3...ZeroAlloc.Templates-v0.3.4) (2026-05-13)


### Documentation

* **comparisons:** add STATEMACHINE + RESILIENCE live sources ([#57](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/57)) ([f1bf462](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f1bf4626dcb5c7fbe5067047df269e55aa087b8e))
* **comparisons:** flip VALIDATION live + add SPECIFICATION source ([#53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/53)) ([8b61e1f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/8b61e1ffe0b5e0343a34c90fca5310325d98acc9))

## [0.3.3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.2...ZeroAlloc.Templates-v0.3.3) (2026-05-13)


### Documentation

* **comparisons:** wire ZA.Results + ZA.ValueObjects live numbers ([#49](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/49)) ([3013062](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/301306204f4e47487ada3d86b048654f28873f5c))

## [0.3.2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.1...ZeroAlloc.Templates-v0.3.2) (2026-05-12)


### Documentation

* **comparisons:** wire ZA.Inject live numbers (vs Jab + MS DI) into INJECT sentinel ([#37](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/37)) ([b32fc34](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b32fc34f400286bcf2e6d3b449f39d279e2b923f))
* **comparisons:** wire ZA.Mediator live numbers into MEDIATOR sentinel ([#33](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/33)) ([a180a4a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/a180a4a96f644f9d0f658d72d317520a241e4164))

## [0.3.1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.3.0...ZeroAlloc.Templates-v0.3.1) (2026-05-12)


### Bug Fixes

* **template:** ship package icon so nuget.org doesn't show the generic die ([#31](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/issues/31)) ([fa7cdc4](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/fa7cdc478865d8130518f0bb911e27c3ca0fc7b9))

## [0.3.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.2.0...ZeroAlloc.Templates-v0.3.0) (2026-05-12)


### Features

* **api:** AOT-publish-ready (compiled model + JsonContext) ([a00fd7f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/a00fd7fa53ae6b66bdee9bf7281483faf8efe09f))
* **bench:** import-comparisons.ps1 + sentinels for per-package numbers ([5256d50](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/5256d50fa69dfe95f643f6b1600beb3f936d8e74))
* **bench:** primitives-only benchmark harness ([104ea07](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/104ea079f2a5e6309631d13e3c7c3fb6071f9af8))
* **template:** NuGet package readme + Shipping:UseStub flag + NBomber numbers ([88c78ff](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/88c78ff06a389abd60a1e2f50b7691cddced8b1b))
* **template:** NuGet package readme + Shipping:UseStub flag + real NBomber numbers ([b9a5d7b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b9a5d7b4b71afd8e86b06d25a0dd3dfc8483c7bb))
* v0.3.0 — AOT publish + primitives benchmark + comparison plumbing ([d3efc53](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d3efc5387cb317535c0267d12a5756cc6def8fa4))


### Bug Fixes

* drop redundant ZA.Rest.Generator package reference (unblocks Renovate) ([e6e7ced](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/e6e7ced8a9af98cb902a79c24abceecef7e6f182))
* **infrastructure:** drop redundant ZA.Rest.Generator package reference ([2421e9c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2421e9ce86f5ffd1e41da397c6f0001c8f7f5408))
* **infrastructure:** GET /orders/{id} via raw SQL + document EF Core AOT limitations ([a8e4e6b](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/a8e4e6be963dbc505f85e42fd1a5226a99296c4c))


### Documentation

* **template:** refresh primitives numbers from BDN full run ([3b45e28](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/3b45e2825bcc94c56234abf421fd5b0edc217fbf))
* **template:** v0.3.0 AOT-led headline + Primitives subsection ([883c135](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/883c1352c6a1381b2145294cf4982c74a812cb8b))

## [0.2.0](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/compare/ZeroAlloc.Templates-v0.1.0...ZeroAlloc.Templates-v0.2.0) (2026-05-11)


### Features

* **api:** Orders endpoints + ZA.Mapping at the boundary ([48e5ed8](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/48e5ed8a9bde307a13daec5cc0cd7f619a0f237e))
* **api:** Program.cs composition root with full ZA stack ([8e7344c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/8e7344c1a40a24e38d03d1a57fb08188ed9cf363))
* **application:** CreateOrder command + handler + validator ([f1a989f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f1a989fb4d0f6f5f30dd07b04c6654181e8155bd))
* **application:** GetOrderById query + handler ([4128da1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/4128da11dc910e9cef5dd0179debf660ef9d576b))
* **bench:** BDN write-pipeline scenario ([fa8dae7](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/fa8dae7dfb87a6e6f5e7326418a97e955c039105))
* **bench:** NBomber read-RPS scenario ([f8b21eb](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f8b21eb2847922e770f195c6ff047a57928892ee))
* **domain:** Order entity with line-aggregation ([9c78c0d](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/9c78c0da3da603686fd6e14a4b0fc2377ccac735))
* **domain:** value objects (OrderId, CustomerId, Money) ([b21db93](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b21db93adef35e4ccccbd9e3cfbc94fdd813f57a))
* **infrastructure:** AppDbContext + Order EF mapping + initial migration ([d4c984a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d4c984a8e69abf8300adde7cab1698dae0238b8c))
* **infrastructure:** IShippingQuoteClient via ZA.Rest + Resilience pipeline ([5aeaa6a](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/5aeaa6a3b41d2640fdc6c4c78257e3896309a229))
* **template:** NuGet template package definition ([5dfadd1](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/5dfadd11533f55fa7135ced1ed51fc3fd5a6fd68))
* ZA-clean Web API template — scaffolds Clean Architecture with 10 ZA.* packages ([8882644](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/888264402187efb0a16456a5bcf6778e2569d004))


### Bug Fixes

* **api:** tighten auth policies to require scope claims ([07fff56](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/07fff56ae96e2e8416af4f909551b9f1c324b69d))
* **application:** hand-roll validator until ZA.Validation generator ships ([189de1f](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/189de1ff188cb9c3a844a5f140e9ca48414e9967))
* **infrastructure:** register IRestSerializer + add scaffolded README with real BDN numbers ([b392011](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/b3920110d6970a8a8d297c188894715e9110a0e0))


### Code Refactoring

* **application:** use UnitResult&lt;E&gt; from ZA.Results; drop unused ZA.Validation reference ([f4d27be](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/f4d27bef52c03bd2ae295dadbf1186a8cf2bb063))


### Documentation

* AGENTS.md + CLAUDE.md + copilot-instructions for template-repo maintainers ([d678e80](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d678e80cb916bbbb3809c4f8c52a6e94671218b5))
* **template:** AGENTS.md + CLAUDE.md + copilot-instructions for scaffolded app ([8a31b15](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/8a31b15bf1e0456508c56938a13dc9ac2d75d75e))
* za-clean tour ([2ac8cc5](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/2ac8cc53e9806d7ef3b94166f33fff8636c895d8))


### Tests

* **arch:** Clean Architecture boundary rules via NetArchTest ([d305ca3](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/d305ca3de528357fbf8e0d026e240c10fd9be2ec))
* **integration:** POST /orders happy-path roundtrip ([3261b0c](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/3261b0cf2aeff3e8f8a8750e3e994f3c5ea37e49))
* **smoke:** template scaffold + build + test gate ([aa8971e](https://github.com/ZeroAlloc-Net/ZeroAlloc.Templates/commit/aa8971ed4228796b21f70690e54272fef603435b))

## Changelog

All notable changes will be documented in this file. Format follows release-please conventions.
