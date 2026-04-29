import axios from "axios";

const api= axios.create({
    baseURL="https://localhost:7268/api"
});

// api.interceptors.request.use((config)=>{
//     const token = localStorage.getItem("token");
//     if(token){
//         config.headers.Authorization= `Bearer ${token}`; 
//     }
//     return config;
// });

export default api;


api.interceptors.request.use    ((config)=>{
    const token = localStorage.getItem("token");

    if(token){
        config.headers.Authorization =`Bearer ${token}`;

        return config;
    }
})


//use interceptor request to configure
