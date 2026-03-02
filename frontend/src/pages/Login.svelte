<script>
    import { navigate } from "../router";
    let email = "";
    let password = "";

    async function handleLogin() {
        const res = await fetch("", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, password }),
        });
        const data = await res.json();
        if (res.ok) {
            localStorage.setItem("token", data.token);
            navigate("/profile");
        }
    }
</script>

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
                    <span class="text-xs font-black text-primary uppercase">
                        Email Address
                    </span>
                    <input
                        bind:value={email}
                        type="email"
                        placeholder="name@company.com"
                        class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                    />
                </div>

                <div
                    class="bg-base-100 p-6 grid gap-2 border-t border-base-300"
                >
                    <span class="text-xs font-black text-primary uppercase">
                        Password
                    </span>
                    <input
                        bind:value={password}
                        type="password"
                        placeholder="••••••••"
                        class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                    />
                </div>
            </div>

            <div
                class="pt-6 px-6 pb-8 bg-base-100 border-base-300 border-t grid"
            >
                <button
                    on:click={handleLogin}
                    class="btn btn-block btn-outline btn-primary text-lg"
                >
                    Sign In
                </button>
            </div>
        </div>
    </div>
</div>
