# One Login service onboarding

## Integration environment

For non-production testing create a service in One Login's integration environment and TRS' pre-production environment.

### Create the service in One Login
1. Sign in to the [GOV.UK One Login admin tool](https://admin.sign-in.service.gov.uk/) and click 'Add a new service'.
1. Enter the new service's name.

### Configure TRS
1. In TRS, navigate to the Application user for the new service (or create one if one doesn't already exist).
1. Check the **OIDC client** checkbox.
1. Enter a client ID. This is typically an abbreviation of the service's name. It must be unique.
1. Enter a client secret. This can be generated with any password generation tool. It should be at least 24 characters long.
1. Enter the redirect URIs and post logout redirect URIs. Developers from the service will need to provide these.
1. Enter an authentication scheme name. This is typically the same as the client ID. It must be unique.
1. Copy the **Client ID** from the One Login admin tool page into the **One Login client ID** text box in TRS.
1. For **Use shared One Login signing key** select **Yes**.
1. Enter the **One Login redirect URI path** and **One Login post logout redirect URI path**. These are typically `/_onelogin/<client ID>/callback` and `/_onelogin/<client ID>/logout-callback`, respectively. These URIs must both be unique.
1. Select a **Record matching policy**.
1. Typically the **App content** fields are not known at this point, but they can be populated if they are.
1. Click **Save changes**.

### Configure the service in One Login
1. Enter the **redirect URI** and **post logout redirect URI**. These are the fully-qualified URIs that align with **One Login redirect URI path** and **One Login post logout redirect URI path** configured in TRS e.g. `https://preprod.authorise-access-to-a-teaching-record.education.gov.uk/_onelogin/<client ID>/callback` and `https://preprod.authorise-access-to-a-teaching-record.education.gov.uk/_onelogin/<client ID>-npq/logout-callback`, respectively.
1. **Sector identifier URI** must be `https://education.gov.uk`.
1. **Scopes** must be `OpenID`, `Email address` and `Phone number`.
1. **Prove users' identities'** must be `Yes`.
1. **Claims** must be `coreIdentityJWT`.
1. **Authentication method** must be `private_key_jwt`.
1. **Public Key** must be a **JWKs URL** of `https://preprod.authorise-access-to-a-teaching-record.education.gov.uk/one-login-jwks`.


## Production environment

When going into production, provide the client ID of the service from the integration environment to the One Login tech team. They will return a template for the production service's configuration based on the client from the integration environment. Typically only the URIs need to be amended/populated and all other configuration can be the same as the integration environment.

Configure the TRS production environment in the same way as was done for pre-production.
