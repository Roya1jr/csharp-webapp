<script>
    import { navigate } from "../router";
    let email = "";
    let password = "";
    let errorMessage = "";
    let isLoading = false;

    async function handleLogin() {
        if (isLoading) return;
        isLoading = true;

        errorMessage = "";

        if (!email.trim() || !password.trim()) {
            errorMessage = "Please fill in all fields.";
            autoClearError();
            isLoading = false;
            return;
        }

        try {
            const res = await fetch("/api/login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    email: email.trim(),
                    password: password.trim(),
                }),
            });

            let data = null;

            try {
                data = await res.json();
            } catch {
                data = {};
            }

            if (res.ok) {
                localStorage.setItem("token", data.token);
                navigate("/profile");
            } else {
                errorMessage = data.message || "Invalid username or password";
                autoClearError();
            }
        } catch {
            errorMessage = "Service unavailable. Check your connection.";
            autoClearError();
        } finally {
            isLoading = false;
        }
    }

    function autoClearError() {
        setTimeout(() => {
            errorMessage = "";
        }, 4000);
    }
</script>

{#if errorMessage}
    <div class="toast toast-top toast-center z-50">
        <div class="alert alert-error shadow-lg flex items-center gap-3">
            <span class="text-sm font-bold uppercase tracking-wide"
                >{errorMessage}</span
            >
        </div>
    </div>
{/if}

<div class="grid min-h-screen place-items-center bg-base-300 p-4">
    <div class="card w-full max-w-lg bg-base-100 shadow-2xl overflow-hidden">
        <div class="bg-primary p-6 text-primary-content">
            <h2 class="text-2xl font-bold uppercase tracking-widest">Login</h2>
            <p class="text-xs opacity-80 uppercase font-black mt-1">
                Enter your credentials to continue
            </p>
        </div>

        <div class="card-body p-0">
            <div class="grid grid-cols-1 gap-px bg-base-300">
                <div class="bg-base-100 p-6 grid gap-2">
                    <span
                        class="text-xs font-black text-primary uppercase leading-none"
                    >
                        Email Address
                    </span>
                    <input
                        bind:value={email}
                        disabled={isLoading}
                        type="email"
                        placeholder="name@company.com"
                        class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                    />
                </div>

                <div
                    class="bg-base-100 p-6 grid gap-2 border-t border-base-300"
                >
                    <span
                        class="text-xs font-black text-primary uppercase leading-none"
                    >
                        Password
                    </span>
                    <input
                        bind:value={password}
                        disabled={isLoading}
                        type="password"
                        placeholder="••••••••"
                        class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                    />
                </div>
            </div>

            <div class="p-6 bg-base-100 border-base-300 border-t grid">
                <button
                    on:click={handleLogin}
                    disabled={isLoading}
                    class="btn btn-block btn-outline btn-primary text-lg"
                >
                    {#if isLoading}
                        <span class="loading loading-spinner"></span>
                        Authenticating...
                    {:else}
                        Sign In
                    {/if}
                </button>

                <p
                    class="text-center text-xs pt-3 font-bold uppercase text-base-content/50"
                >
                    Don't have an account?
                    <a
                        href="/register"
                        class="text-primary hover:underline ml-1">Register</a
                    >
                </p>
            </div>
        </div>
    </div>
</div>
