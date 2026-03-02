<script>
    import { navigate } from "../router";
    let email = "";
    let password = "";
    let name = "";
    let surname = "";

    async function handleRegister() {
        const res = await fetch("", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ name, surname, email, password }),
        });

        const data = await res.json();
        if (res.ok) {
            localStorage.setItem("token", data.token);
            navigate("/profile");
        }
    }
</script>

<div class="grid min-h-screen lg:grid-cols-2 bg-base-300">
    <div
        class="hidden lg:grid place-items-center bg-primary text-primary-content p-12"
    >
        <div>
            <h1 class="text-6xl font-bold mb-6 tracking-tighter">Join Us.</h1>
            <p class="text-xl opacity-90 leading-relaxed max-w-md">
                Create an account to access your personalized dashboard and
                real-time data from our C# API.
            </p>
        </div>
    </div>

    <div class="grid place-items-center p-4">
        <div
            class="card w-full max-w-lg bg-base-100 shadow-2xl overflow-hidden"
        >
            <div class="bg-secondary p-6 text-secondary-content">
                <h2 class="text-2xl font-bold uppercase tracking-widest">
                    Register
                </h2>
                <p class="text-xs opacity-80 uppercase font-black mt-1">
                    Start your journey with us today
                </p>
            </div>

            <div class="card-body p-0">
                <div class="grid grid-cols-1 md:grid-cols-2 gap-px bg-base-300">
                    <div class="bg-base-100 p-6 grid gap-1">
                        <span class="text-xs font-black text-primary uppercase"
                            >First Name</span
                        >
                        <input
                            bind:value={name}
                            type="text"
                            placeholder="John"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 border-t md:border-t-0 md:border-l border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Last Name</span
                        >
                        <input
                            bind:value={surname}
                            type="text"
                            placeholder="Doe"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Email Address</span
                        >
                        <input
                            bind:value={email}
                            type="email"
                            placeholder="john@example.com"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>

                    <div
                        class="bg-base-100 p-6 grid gap-1 col-span-1 md:col-span-2 border-t border-base-300"
                    >
                        <span class="text-xs font-black text-primary uppercase"
                            >Password</span
                        >
                        <input
                            bind:value={password}
                            type="password"
                            placeholder="••••••••••••"
                            class="input input-ghost p-0 text-xl focus:bg-transparent focus:outline-none focus:text-secondary h-auto transition-colors duration-200"
                        />
                    </div>
                </div>

                <div
                    class="p-6 bg-base-100 border-t border-base-300 grid gap-4"
                >
                    <button
                        on:click|preventDefault={handleRegister}
                        class="btn btn-block btn-outline btn-primary text-lg uppercase tracking-widest"
                    >
                        Create Account
                    </button>

                    <p
                        class="text-center text-xs font-bold uppercase text-base-content/50"
                    >
                        Already have an account?
                        <a
                            href="/login"
                            class="text-primary hover:underline ml-1">Login</a
                        >
                    </p>
                </div>
            </div>
        </div>
    </div>
</div>
