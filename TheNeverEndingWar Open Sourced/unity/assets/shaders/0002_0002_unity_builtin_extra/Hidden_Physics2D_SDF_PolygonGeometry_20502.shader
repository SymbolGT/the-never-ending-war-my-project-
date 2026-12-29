//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Hidden/Physics2D/SDF_PolygonGeometry" {
Properties {

}
SubShader {
 LOD 100
 Tags { "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 Pass {
  LOD 100
  Tags { "QUEUE" = "Transparent" "RenderType" = "Transparent" }
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 6157
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es
#ifdef GL_ARB_shader_storage_buffer_object
#extension GL_ARB_shader_storage_buffer_object : enable
#endif
#ifdef GL_ARB_shader_image_load_store
#extension GL_ARB_shader_image_load_store : enable
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 hlslcc_mtx4x4transform_plane_matrix[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform ShaderConstants {
#endif
	UNITY_UNIFORM float                thickness;
	UNITY_UNIFORM float                fillAlpha;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[28] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_FILLCOLOR0;
out mediump float vs_RADIUS0;
mediump  vec4 phase0_Output0_4;
out mediump float vs_THICKNESS0;
flat out highp uint vs_FLAGS0;
out highp vec2 vs_POINTS0;
out highp vec2 vs_POINTS1;
out highp vec2 vs_POINTS2;
out highp vec2 vs_POINTS3;
out highp vec2 vs_POINTS4;
out highp vec2 vs_POINTS5;
out highp vec2 vs_POINTS6;
out highp vec2 vs_POINTS7;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
bvec4 u_xlatb4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
mediump vec4 u_xlat16_7;
float u_xlat8;
bvec2 u_xlatb8;
vec4 u_xlat9;
vec3 u_xlat18;
float u_xlat22;
ivec2 u_xlati23;
vec2 u_xlat24;
float u_xlat32;
int u_xlati32;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}

void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 3]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat2.xy = min(u_xlat1.zw, u_xlat1.xy);
    u_xlat2.zw = max(u_xlat1.zw, u_xlat1.xy);
    u_xlat3 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 3]));
    u_xlatb4 = lessThan(ivec4(1, 2, 3, 4), floatBitsToInt(u_xlat3.xxxx));
    u_xlat2 = (u_xlatb4.x) ? u_xlat2 : u_xlat1.xyxy;
    u_xlat5.xy = min(u_xlat0.xy, u_xlat2.xy);
    u_xlat5.zw = max(u_xlat0.xy, u_xlat2.zw);
    u_xlat2 = (u_xlatb4.y) ? u_xlat5 : u_xlat2;
    u_xlat2 = (u_xlatb4.x) ? u_xlat2 : u_xlat1.xyxy;
    u_xlat5.xy = min(u_xlat0.zw, u_xlat2.xy);
    u_xlat5.zw = max(u_xlat0.zw, u_xlat2.zw);
    u_xlat5 = (u_xlatb4.z) ? u_xlat5 : u_xlat2;
    u_xlat2 = (u_xlatb4.y) ? u_xlat5 : u_xlat2;
    u_xlat5 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 3]));
    u_xlat6.xy = min(u_xlat2.xy, u_xlat5.xy);
    u_xlat6.zw = max(u_xlat2.zw, u_xlat5.xy);
    u_xlat6 = (u_xlatb4.w) ? u_xlat6 : u_xlat2;
    u_xlat2 = (u_xlatb4.z) ? u_xlat6 : u_xlat2;
    u_xlat6.xy = min(u_xlat5.zw, u_xlat2.xy);
    u_xlat6.zw = max(u_xlat5.zw, u_xlat2.zw);
    u_xlatb4.xyz = lessThan(ivec4(5, 6, 7, 0), floatBitsToInt(u_xlat3.xxxx)).xyz;
    u_xlat6 = (u_xlatb4.x) ? u_xlat6 : u_xlat2;
    u_xlat2 = (u_xlatb4.w) ? u_xlat6 : u_xlat2;
    u_xlat6 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 3]));
    u_xlat7.xy = min(u_xlat2.xy, u_xlat6.xy);
    u_xlat7.zw = max(u_xlat2.zw, u_xlat6.xy);
    u_xlat7 = (u_xlatb4.y) ? u_xlat7 : u_xlat2;
    u_xlat2 = (u_xlatb4.x) ? u_xlat7 : u_xlat2;
    u_xlat7.xy = min(u_xlat6.zw, u_xlat2.xy);
    u_xlat7.zw = max(u_xlat6.zw, u_xlat2.zw);
    u_xlat7 = (u_xlatb4.z) ? u_xlat7 : u_xlat2;
    u_xlat2 = (u_xlatb4.y) ? u_xlat7 : u_xlat2;
    u_xlat4.xy = (-u_xlat2.xy) + u_xlat2.zw;
    u_xlat2.xy = u_xlat2.zw + u_xlat2.xy;
    u_xlat22 = max(u_xlat4.y, u_xlat4.x);
    u_xlat22 = u_xlat22 * 0.5 + u_xlat3.y;
    u_xlat4.xy = u_xlat2.xy * vec2(0.5, 0.5);
    u_xlat4.xy = in_POSITION0.xy * vec2(u_xlat22) + u_xlat4.xy;
    u_xlat7 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat32 = u_xlat4.y * u_xlat7.w;
    u_xlat32 = u_xlat7.z * u_xlat4.x + (-u_xlat32);
    u_xlat4.x = dot(u_xlat7.wz, u_xlat4.xy);
    u_xlat4.y = u_xlat7.y + u_xlat4.x;
    u_xlat7.x = u_xlat7.x + u_xlat32;
    u_xlat4.x = u_xlat7.x;
    u_xlatb8.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 0, 0)).xy;
    u_xlat4.z = u_xlat3.z;
    u_xlat7.yz = (u_xlatb8.y) ? u_xlat4.zy : u_xlat4.yz;
    u_xlat7.xyz = (u_xlatb8.y) ? u_xlat7.xyz : u_xlat4.zyx;
    u_xlat7.xyz = (int(transform_plane) != 0) ? u_xlat7.xyz : u_xlat4.xyz;
    u_xlat18.xyz = u_xlat4.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat4.xyw = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat4.xxx + u_xlat18.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat4.zzz + u_xlat4.xyw;
    u_xlat4.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat4.xyz;
    u_xlat4.xyz = (u_xlatb8.x) ? u_xlat4.xyz : u_xlat7.xyz;
    u_xlat7 = u_xlat4.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat7 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat4.xxxx + u_xlat7;
    u_xlat4 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat4.zzzz + u_xlat7;
    u_xlat4 = u_xlat4 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat7 = u_xlat4.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat7 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat4.xxxx + u_xlat7;
    u_xlat7 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat4.zzzz + u_xlat7;
    u_xlat4 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat4.wwww + u_xlat7;
    gl_Position = u_xlat4;
    vs_TEXCOORD0 = in_POSITION0;
    u_xlat7 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 3]));
    vs_COLOR0 = u_xlat7;
    u_xlat9.w = u_xlat7.w * fillAlpha;
    u_xlat9.xyz = u_xlat7.xyz;
    u_xlati23.xy = ivec2(uvec2(uint(floatBitsToUint(u_xlat3.w)) & uint(2u), uint(floatBitsToUint(u_xlat3.w)) & uint(1u)));
    u_xlat16_7 = (u_xlati23.x != 0) ? u_xlat9 : u_xlat7;
    vs_FILLCOLOR0 = (u_xlati23.y != 0) ? u_xlat16_7 : vec4(0.0, 0.0, 0.0, 0.0);
    u_xlati23.x = (u_xlati23.x != 0) ? int(16) : int(0);
    u_xlati23.y = (u_xlati23.y != 0) ? int(32) : int(0);
    u_xlat4.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat4.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat4.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat32 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat32 = sqrt(u_xlat32);
    u_xlat4.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat4.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat4.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat4.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat4.x = sqrt(u_xlat4.x);
    u_xlat32 = u_xlat32 + u_xlat4.x;
    u_xlat32 = u_xlat32 * 0.5;
    u_xlat32 = (u_xlatb8.x) ? u_xlat32 : 1.0;
    u_xlat32 = u_xlat32 * u_xlat22;
    u_xlat22 = float(1.0) / float(u_xlat22);
    u_xlat4.x = _ScreenParams.y * hlslcc_mtx4x4glstate_matrix_projection[1].y;
    u_xlat4.x = u_xlat4.x * 0.5;
    u_xlat4.x = u_xlat4.w / u_xlat4.x;
    u_xlat24.x = abs(u_xlat4.x);
    u_xlat8 = _ScreenParams.y * 0.5;
    u_xlat4.x = unity_OrthoParams.x / u_xlat8;
    u_xlatb8.x = unity_OrthoParams.w==1.0;
    u_xlat4.y = float(0.833333313);
    u_xlat24.y = float(1.20000005);
    u_xlat4.xy = (u_xlatb8.x) ? u_xlat4.xy : u_xlat24.xy;
    u_xlat32 = u_xlat4.x / u_xlat32;
    u_xlat32 = u_xlat32 * thickness;
    u_xlat4.y = u_xlat4.y * u_xlat32;
    u_xlat4.x = u_xlat3.y * u_xlat22;
    u_xlati32 = int(int_bitfieldInsert(u_xlati23.x, floatBitsToInt(u_xlat3.x), 0 & int(0x1F), 4));
    vs_FLAGS0 = uint(u_xlati23.y) + uint(u_xlati32);
    phase0_Output0_4.xy = u_xlat4.xy;
    u_xlat1 = (-u_xlat2.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat1;
    vs_POINTS0.xy = u_xlat1.xy * vec2(u_xlat22);
    vs_POINTS1.xy = u_xlat1.zw * vec2(u_xlat22);
    u_xlat0 = (-u_xlat2.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat0;
    vs_POINTS2.xy = u_xlat0.xy * vec2(u_xlat22);
    vs_POINTS3.xy = u_xlat0.zw * vec2(u_xlat22);
    u_xlat0 = (-u_xlat2.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat5;
    u_xlat1 = (-u_xlat2.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat6;
    vs_POINTS4.xy = u_xlat0.xy * vec2(u_xlat22);
    vs_POINTS5.xy = u_xlat0.zw * vec2(u_xlat22);
    vs_POINTS6.xy = u_xlat1.xy * vec2(u_xlat22);
    vs_POINTS7.xy = u_xlat1.zw * vec2(u_xlat22);
vs_RADIUS0 = phase0_Output0_4.x;
vs_THICKNESS0 = phase0_Output0_4.y;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_FILLCOLOR0;
in mediump  float vs_RADIUS0;
in mediump  float vs_THICKNESS0;
flat in highp  uint vs_FLAGS0;
in highp  vec2 vs_POINTS0;
in highp  vec2 vs_POINTS1;
in highp  vec2 vs_POINTS2;
in highp  vec2 vs_POINTS3;
in highp  vec2 vs_POINTS4;
in highp  vec2 vs_POINTS5;
in highp  vec2 vs_POINTS6;
in highp  vec2 vs_POINTS7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
ivec3 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
bool u_xlatb1;
vec2 u_xlat2;
bvec4 u_xlatb2;
vec2 u_xlat3;
bvec4 u_xlatb3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
float u_xlat8;
bool u_xlatb8;
float u_xlat9;
float u_xlat10;
float u_xlat14;
vec2 u_xlat15;
vec2 u_xlat16;
float u_xlat21;
int u_xlati21;
bool u_xlatb21;
mediump float u_xlat16_26;
mediump float u_xlat16_27;
highp vec4 phase0_Input0_6[8];
void main()
{
phase0_Input0_6[0].xy = vs_POINTS0;
phase0_Input0_6[1].xy = vs_POINTS1;
phase0_Input0_6[2].xy = vs_POINTS2;
phase0_Input0_6[3].xy = vs_POINTS3;
phase0_Input0_6[4].xy = vs_POINTS4;
phase0_Input0_6[5].xy = vs_POINTS5;
phase0_Input0_6[6].xy = vs_POINTS6;
phase0_Input0_6[7].xy = vs_POINTS7;
    u_xlati0.xyz = ivec3(uvec3(uint(vs_FLAGS0) & uint(15u), uint(vs_FLAGS0) & uint(16u), uint(vs_FLAGS0) & uint(32u)));
    u_xlat1.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[0].xy);
    u_xlat2.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlatb3 = lessThan(ivec4(0, 1, 2, 3), u_xlati0.xxxx);
    if(u_xlatb3.x){
        u_xlati21 = u_xlati0.x + int(0xFFFFFFFFu);
        u_xlat15.xy = (-phase0_Input0_6[u_xlati21].yx) + phase0_Input0_6[0].yx;
        u_xlat16.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[u_xlati21].xy);
        u_xlat21 = dot(u_xlat16.yx, u_xlat15.xy);
        u_xlat4.x = dot(u_xlat15.xy, u_xlat15.xy);
        u_xlat4.x = float(1.0) / float(u_xlat4.x);
        u_xlat21 = u_xlat21 * u_xlat4.x;
        u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
        u_xlat4.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat16.xy;
        u_xlat21 = dot(u_xlat4.xy, u_xlat4.xy);
        u_xlat2.x = min(u_xlat21, u_xlat2.x);
        u_xlat21 = u_xlat15.y * u_xlat16.y;
        u_xlat21 = u_xlat16.x * u_xlat15.x + (-u_xlat21);
        u_xlatb21 = u_xlat21>=0.0;
        u_xlat2.y = (u_xlatb21) ? 1.0 : -1.0;
    } else {
        u_xlat2.y = -1.0;
    }
    u_xlat15.xy = (-phase0_Input0_6[0].yx) + phase0_Input0_6[1].yx;
    u_xlat21 = dot(u_xlat1.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat1.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat4.x = min(u_xlat21, u_xlat2.x);
    u_xlat21 = u_xlat15.y * u_xlat1.y;
    u_xlat21 = u_xlat1.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat4.y = (u_xlatb21) ? 1.0 : u_xlat2.y;
    u_xlat1.xy = (u_xlatb3.y) ? u_xlat4.xy : u_xlat2.xy;
    u_xlat1.xy = (u_xlatb3.x) ? u_xlat1.xy : u_xlat2.xy;
    u_xlat15.xy = (-phase0_Input0_6[1].yx) + phase0_Input0_6[2].yx;
    u_xlat2.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[1].xy);
    u_xlat21 = dot(u_xlat2.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat4.x = min(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat15.y * u_xlat2.y;
    u_xlat21 = u_xlat2.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat4.y = (u_xlatb21) ? 1.0 : u_xlat1.y;
    u_xlat15.xy = (u_xlatb3.z) ? u_xlat4.xy : u_xlat1.xy;
    u_xlat1.xy = (u_xlatb3.y) ? u_xlat15.xy : u_xlat1.xy;
    u_xlat15.xy = (-phase0_Input0_6[2].yx) + phase0_Input0_6[3].yx;
    u_xlat2.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[2].xy);
    u_xlat21 = dot(u_xlat2.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat3.x = min(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat15.y * u_xlat2.y;
    u_xlat21 = u_xlat2.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat3.y = (u_xlatb21) ? 1.0 : u_xlat1.y;
    u_xlat15.xy = (u_xlatb3.w) ? u_xlat3.xy : u_xlat1.xy;
    u_xlat1.xy = (u_xlatb3.z) ? u_xlat15.xy : u_xlat1.xy;
    u_xlatb2 = lessThan(ivec4(4, 5, 6, 7), u_xlati0.xxxx);
    u_xlat0.xw = (-phase0_Input0_6[3].yx) + phase0_Input0_6[4].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[3].xy);
    u_xlat3.x = dot(u_xlat15.yx, u_xlat0.xw);
    u_xlat10 = dot(u_xlat0.xw, u_xlat0.xw);
    u_xlat10 = float(1.0) / float(u_xlat10);
    u_xlat3.x = u_xlat10 * u_xlat3.x;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat0.wx) * u_xlat3.xx + u_xlat15.xy;
    u_xlat3.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat1.x, u_xlat3.x);
    u_xlat21 = u_xlat0.w * u_xlat15.y;
    u_xlat0.x = u_xlat15.x * u_xlat0.x + (-u_xlat21);
    u_xlatb0 = u_xlat0.x>=0.0;
    u_xlat3.y = (u_xlatb0) ? 1.0 : u_xlat1.y;
    u_xlat0.xw = (u_xlatb2.x) ? u_xlat3.xy : u_xlat1.xy;
    u_xlat0.xw = (u_xlatb3.w) ? u_xlat0.xw : u_xlat1.xy;
    u_xlat1.xy = (-phase0_Input0_6[4].yx) + phase0_Input0_6[5].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[4].xy);
    u_xlat3.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat10 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat10 = float(1.0) / float(u_xlat10);
    u_xlat3.x = u_xlat10 * u_xlat3.x;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat1.yx) * u_xlat3.xx + u_xlat15.xy;
    u_xlat3.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat0.x, u_xlat3.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat3.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.y) ? u_xlat3.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.x) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat1.xy = (-phase0_Input0_6[5].yx) + phase0_Input0_6[6].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[5].xy);
    u_xlat2.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat3.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat3.x = float(1.0) / float(u_xlat3.x);
    u_xlat2.x = u_xlat2.x * u_xlat3.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat1.yx) * u_xlat2.xx + u_xlat15.xy;
    u_xlat2.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat0.x, u_xlat2.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat3.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.z) ? u_xlat3.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.y) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat1.xy = (-phase0_Input0_6[6].yx) + phase0_Input0_6[7].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[6].xy);
    u_xlat2.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat9 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat9 = float(1.0) / float(u_xlat9);
    u_xlat2.x = u_xlat9 * u_xlat2.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xy = (-u_xlat1.yx) * u_xlat2.xx + u_xlat15.xy;
    u_xlat2.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat2.x = min(u_xlat0.x, u_xlat2.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat2.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.w) ? u_xlat2.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.z) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat1.x = vs_THICKNESS0 + vs_RADIUS0;
    u_xlat8 = (-u_xlat0.w) * u_xlat0.x + u_xlat1.x;
    u_xlatb8 = u_xlat8<0.0;
    if(u_xlatb8){discard;}
    u_xlat8 = (-u_xlat1.x) + vs_RADIUS0;
    u_xlat1.x = u_xlat0.w * u_xlat0.x + (-u_xlat1.x);
    u_xlat8 = float(1.0) / u_xlat8;
    u_xlat1.x = u_xlat8 * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat8 = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat8;
    u_xlat1.x = u_xlat1.x * vs_FILLCOLOR0.w;
    u_xlat16_5.xyz = (u_xlati0.z != 0) ? vs_FILLCOLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_26 = (u_xlati0.z != 0) ? u_xlat1.x : 0.0;
    u_xlat0.x = u_xlat0.w * u_xlat0.x + (-vs_RADIUS0);
    u_xlat0.x = abs(u_xlat0.x) + (-vs_THICKNESS0);
    u_xlat14 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0.x = u_xlat14 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat14 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat14;
    u_xlat0.x = u_xlat0.x * vs_COLOR0.w;
    u_xlat16_6.xyz = (u_xlati0.y != 0) ? vs_COLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_27 = (u_xlati0.y != 0) ? u_xlat0.x : 0.0;
    u_xlat0.xyz = vec3(u_xlat16_26) * u_xlat16_5.xyz;
    u_xlat21 = (-u_xlat16_27) + 1.0;
    u_xlat0.xyz = vec3(u_xlat21) * u_xlat0.xyz;
    u_xlat0.xyz = u_xlat16_6.xyz * vec3(u_xlat16_27) + u_xlat0.xyz;
    u_xlat1.w = u_xlat16_26 * u_xlat21 + u_xlat16_27;
    u_xlat21 = float(1.0) / float(u_xlat1.w);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat0.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 13848 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#ifdef GL_ARB_shader_storage_buffer_object
#extension GL_ARB_shader_storage_buffer_object : enable
#endif
#ifdef GL_ARB_shader_image_load_store
#extension GL_ARB_shader_image_load_store : enable
#endif
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4transform_plane_matrix[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform ShaderConstants {
#endif
	UNITY_UNIFORM float                thickness;
	UNITY_UNIFORM float                fillAlpha;
	UNITY_UNIFORM int                transform_plane;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
 struct element_buffer_type {
	uint[28] value;
};

layout(std430, binding = 0) readonly buffer element_buffer {
	element_buffer_type element_buffer_buf[];
};
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec4 vs_FILLCOLOR0;
out mediump float vs_RADIUS0;
mediump  vec4 phase0_Output0_4;
out mediump float vs_THICKNESS0;
flat out highp uint vs_FLAGS0;
out highp vec2 vs_POINTS0;
out highp vec2 vs_POINTS1;
out highp vec2 vs_POINTS2;
out highp vec2 vs_POINTS3;
out highp vec2 vs_POINTS4;
out highp vec2 vs_POINTS5;
out highp vec2 vs_POINTS6;
out highp vec2 vs_POINTS7;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
ivec2 u_xlati7;
bvec4 u_xlatb7;
vec4 u_xlat8;
mediump vec4 u_xlat16_8;
vec4 u_xlat9;
float u_xlat10;
vec2 u_xlat20;
vec2 u_xlat21;
bvec2 u_xlatb21;
vec2 u_xlat29;
int u_xlati30;
float u_xlat35;
int u_xlati35;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}

void main()
{
    u_xlat0 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(0 >> 2) + 3]));
    u_xlat1 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(16 >> 2) + 3]));
    u_xlat2 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(32 >> 2) + 3]));
    u_xlat3 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(48 >> 2) + 3]));
    u_xlat4 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(64 >> 2) + 3]));
    u_xlat5 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(80 >> 2) + 3]));
    u_xlat6 = vec4(uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 0]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 1]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 2]), uintBitsToFloat(element_buffer_buf[gl_InstanceID].value[(96 >> 2) + 3]));
    u_xlati7.xy = ivec2(uvec2(uint(floatBitsToUint(u_xlat5.w)) & uint(2u), uint(floatBitsToUint(u_xlat5.w)) & uint(1u)));
    u_xlat8.w = u_xlat6.w * fillAlpha;
    u_xlat8.xyz = u_xlat6.xyz;
    u_xlat16_8 = (u_xlati7.x != 0) ? u_xlat8 : u_xlat6;
    vs_FILLCOLOR0 = (u_xlati7.y != 0) ? u_xlat16_8 : vec4(0.0, 0.0, 0.0, 0.0);
    u_xlati7.x = (u_xlati7.x != 0) ? int(16) : int(0);
    u_xlati7.y = (u_xlati7.y != 0) ? int(32) : int(0);
    u_xlati35 = int(int_bitfieldInsert(u_xlati7.x, floatBitsToInt(u_xlat5.x), 0 & int(0x1F), 4));
    vs_FLAGS0 = uint(u_xlati7.y) + uint(u_xlati35);
    u_xlatb7 = lessThan(ivec4(1, 2, 3, 4), floatBitsToInt(u_xlat5.xxxx));
    u_xlat8.xy = min(u_xlat1.zw, u_xlat1.xy);
    u_xlat8.zw = max(u_xlat1.zw, u_xlat1.xy);
    u_xlat8 = (u_xlatb7.x) ? u_xlat8 : u_xlat1.xyxy;
    u_xlat9.xy = min(u_xlat2.xy, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat2.xy, u_xlat8.zw);
    u_xlat8 = (u_xlatb7.y) ? u_xlat9 : u_xlat8;
    u_xlat8 = (u_xlatb7.x) ? u_xlat8 : u_xlat1.xyxy;
    u_xlat9.xy = min(u_xlat2.zw, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat2.zw, u_xlat8.zw);
    u_xlat9 = (u_xlatb7.z) ? u_xlat9 : u_xlat8;
    u_xlat8 = (u_xlatb7.y) ? u_xlat9 : u_xlat8;
    u_xlat9.xy = min(u_xlat3.xy, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat3.xy, u_xlat8.zw);
    u_xlat9 = (u_xlatb7.w) ? u_xlat9 : u_xlat8;
    u_xlat8 = (u_xlatb7.z) ? u_xlat9 : u_xlat8;
    u_xlatb7.xyz = lessThan(ivec4(5, 6, 7, 0), floatBitsToInt(u_xlat5.xxxx)).xyz;
    u_xlat9.xy = min(u_xlat3.zw, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat3.zw, u_xlat8.zw);
    u_xlat9 = (u_xlatb7.x) ? u_xlat9 : u_xlat8;
    u_xlat8 = (u_xlatb7.w) ? u_xlat9 : u_xlat8;
    u_xlat9.xy = min(u_xlat4.xy, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat4.xy, u_xlat8.zw);
    u_xlat9 = (u_xlatb7.y) ? u_xlat9 : u_xlat8;
    u_xlat8 = (u_xlatb7.x) ? u_xlat9 : u_xlat8;
    u_xlat9.xy = min(u_xlat4.zw, u_xlat8.xy);
    u_xlat9.zw = max(u_xlat4.zw, u_xlat8.zw);
    u_xlat9 = (u_xlatb7.z) ? u_xlat9 : u_xlat8;
    u_xlat7 = (u_xlatb7.y) ? u_xlat9 : u_xlat8;
    u_xlat9.xy = u_xlat7.zw + u_xlat7.xy;
    u_xlat29.xy = u_xlat9.xy * vec2(0.5, 0.5);
    u_xlat7.xy = (-u_xlat7.xy) + u_xlat7.zw;
    u_xlat35 = max(u_xlat7.y, u_xlat7.x);
    u_xlat35 = u_xlat35 * 0.5 + u_xlat5.y;
    u_xlat7.x = float(1.0) / float(u_xlat35);
    u_xlat1 = (-u_xlat9.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat1;
    vs_POINTS0.xy = u_xlat1.xy * u_xlat7.xx;
    vs_POINTS1.xy = u_xlat1.zw * u_xlat7.xx;
    u_xlat1 = (-u_xlat9.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat2;
    vs_POINTS2.xy = u_xlat1.xy * u_xlat7.xx;
    vs_POINTS3.xy = u_xlat1.zw * u_xlat7.xx;
    u_xlat1 = (-u_xlat9.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat3;
    vs_POINTS4.xy = u_xlat1.xy * u_xlat7.xx;
    vs_POINTS5.xy = u_xlat1.zw * u_xlat7.xx;
    u_xlat1 = (-u_xlat9.xyxy) * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat4;
    vs_POINTS6.xy = u_xlat1.xy * u_xlat7.xx;
    vs_POINTS7.xy = u_xlat1.zw * u_xlat7.xx;
    u_xlat1.x = u_xlat5.y * u_xlat7.x;
    u_xlat21.xy = in_POSITION0.xy * vec2(u_xlat35) + u_xlat29.xy;
    u_xlat2.x = u_xlat0.w * u_xlat21.y;
    u_xlat2.x = u_xlat0.z * u_xlat21.x + (-u_xlat2.x);
    u_xlat2.x = u_xlat0.x + u_xlat2.x;
    u_xlat0.x = dot(u_xlat0.wz, u_xlat21.xy);
    u_xlat5.y = u_xlat0.y + u_xlat0.x;
    u_xlat0.xyz = u_xlat5.yyy * hlslcc_mtx4x4transform_plane_matrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[0].xyz * u_xlat2.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[2].xyz * u_xlat5.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4transform_plane_matrix[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb21.xy = equal(ivec4(ivec4(transform_plane, transform_plane, transform_plane, transform_plane)), ivec4(3, 1, 3, 1)).xy;
    u_xlat2.yz = (u_xlatb21.y) ? u_xlat5.zy : u_xlat5.yz;
    u_xlat5.x = u_xlat2.x;
    u_xlat2.xyz = (u_xlatb21.y) ? u_xlat2.xyz : u_xlat5.zyx;
    u_xlat2.xyz = (int(transform_plane) != 0) ? u_xlat2.xyz : u_xlat5.xyz;
    u_xlat0.xyz = (u_xlatb21.x) ? u_xlat0.xyz : u_xlat2.xyz;
    u_xlati30 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat2 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat2;
    u_xlat2 = u_xlat2 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati30 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati30] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati30 + 2)] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati30 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlatb0 = unity_OrthoParams.w==1.0;
    if(u_xlatb0){
        u_xlat0.x = _ScreenParams.y * 0.5;
        u_xlat0.x = unity_OrthoParams.x / u_xlat0.x;
        u_xlat10 = 0.833333313;
    } else {
        u_xlat20.x = _ScreenParams.y * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati30 + 1)].y;
        u_xlat20.x = u_xlat20.x * 0.5;
        u_xlat0.x = u_xlat2.w / u_xlat20.x;
        u_xlat0.x = abs(u_xlat0.x);
        u_xlat10 = 1.20000005;
    }
    u_xlat3.x = hlslcc_mtx4x4transform_plane_matrix[0].x;
    u_xlat3.y = hlslcc_mtx4x4transform_plane_matrix[1].x;
    u_xlat3.z = hlslcc_mtx4x4transform_plane_matrix[2].x;
    u_xlat20.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat3.x = hlslcc_mtx4x4transform_plane_matrix[0].y;
    u_xlat3.y = hlslcc_mtx4x4transform_plane_matrix[1].y;
    u_xlat3.z = hlslcc_mtx4x4transform_plane_matrix[2].y;
    u_xlat20.y = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat20.xy = sqrt(u_xlat20.xy);
    u_xlat20.x = u_xlat20.y + u_xlat20.x;
    u_xlat20.x = u_xlat20.x * 0.5;
    u_xlat20.x = (u_xlatb21.x) ? u_xlat20.x : 1.0;
    u_xlat20.x = u_xlat20.x * u_xlat35;
    u_xlat0.x = u_xlat0.x / u_xlat20.x;
    u_xlat0.x = u_xlat0.x * thickness;
    u_xlat1.y = u_xlat10 * u_xlat0.x;
    gl_Position = u_xlat2;
    vs_TEXCOORD0 = in_POSITION0;
    vs_COLOR0 = u_xlat6;
    phase0_Output0_4.xy = u_xlat1.xy;
vs_RADIUS0 = phase0_Output0_4.x;
vs_THICKNESS0 = phase0_Output0_4.y;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
in highp  vec4 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
in mediump  vec4 vs_FILLCOLOR0;
in mediump  float vs_RADIUS0;
in mediump  float vs_THICKNESS0;
flat in highp  uint vs_FLAGS0;
in highp  vec2 vs_POINTS0;
in highp  vec2 vs_POINTS1;
in highp  vec2 vs_POINTS2;
in highp  vec2 vs_POINTS3;
in highp  vec2 vs_POINTS4;
in highp  vec2 vs_POINTS5;
in highp  vec2 vs_POINTS6;
in highp  vec2 vs_POINTS7;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
ivec3 u_xlati0;
bool u_xlatb0;
vec4 u_xlat1;
bool u_xlatb1;
vec2 u_xlat2;
bvec4 u_xlatb2;
vec2 u_xlat3;
bvec4 u_xlatb3;
vec2 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
float u_xlat8;
bool u_xlatb8;
float u_xlat9;
float u_xlat10;
float u_xlat14;
vec2 u_xlat15;
vec2 u_xlat16;
float u_xlat21;
int u_xlati21;
bool u_xlatb21;
mediump float u_xlat16_26;
mediump float u_xlat16_27;
highp vec4 phase0_Input0_6[8];
void main()
{
phase0_Input0_6[0].xy = vs_POINTS0;
phase0_Input0_6[1].xy = vs_POINTS1;
phase0_Input0_6[2].xy = vs_POINTS2;
phase0_Input0_6[3].xy = vs_POINTS3;
phase0_Input0_6[4].xy = vs_POINTS4;
phase0_Input0_6[5].xy = vs_POINTS5;
phase0_Input0_6[6].xy = vs_POINTS6;
phase0_Input0_6[7].xy = vs_POINTS7;
    u_xlati0.xyz = ivec3(uvec3(uint(vs_FLAGS0) & uint(15u), uint(vs_FLAGS0) & uint(16u), uint(vs_FLAGS0) & uint(32u)));
    u_xlat1.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[0].xy);
    u_xlat2.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlatb3 = lessThan(ivec4(0, 1, 2, 3), u_xlati0.xxxx);
    if(u_xlatb3.x){
        u_xlati21 = u_xlati0.x + int(0xFFFFFFFFu);
        u_xlat15.xy = (-phase0_Input0_6[u_xlati21].yx) + phase0_Input0_6[0].yx;
        u_xlat16.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[u_xlati21].xy);
        u_xlat21 = dot(u_xlat16.yx, u_xlat15.xy);
        u_xlat4.x = dot(u_xlat15.xy, u_xlat15.xy);
        u_xlat4.x = float(1.0) / float(u_xlat4.x);
        u_xlat21 = u_xlat21 * u_xlat4.x;
        u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
        u_xlat4.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat16.xy;
        u_xlat21 = dot(u_xlat4.xy, u_xlat4.xy);
        u_xlat2.x = min(u_xlat21, u_xlat2.x);
        u_xlat21 = u_xlat15.y * u_xlat16.y;
        u_xlat21 = u_xlat16.x * u_xlat15.x + (-u_xlat21);
        u_xlatb21 = u_xlat21>=0.0;
        u_xlat2.y = (u_xlatb21) ? 1.0 : -1.0;
    } else {
        u_xlat2.y = -1.0;
    }
    u_xlat15.xy = (-phase0_Input0_6[0].yx) + phase0_Input0_6[1].yx;
    u_xlat21 = dot(u_xlat1.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat1.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat4.x = min(u_xlat21, u_xlat2.x);
    u_xlat21 = u_xlat15.y * u_xlat1.y;
    u_xlat21 = u_xlat1.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat4.y = (u_xlatb21) ? 1.0 : u_xlat2.y;
    u_xlat1.xy = (u_xlatb3.y) ? u_xlat4.xy : u_xlat2.xy;
    u_xlat1.xy = (u_xlatb3.x) ? u_xlat1.xy : u_xlat2.xy;
    u_xlat15.xy = (-phase0_Input0_6[1].yx) + phase0_Input0_6[2].yx;
    u_xlat2.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[1].xy);
    u_xlat21 = dot(u_xlat2.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat4.x = min(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat15.y * u_xlat2.y;
    u_xlat21 = u_xlat2.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat4.y = (u_xlatb21) ? 1.0 : u_xlat1.y;
    u_xlat15.xy = (u_xlatb3.z) ? u_xlat4.xy : u_xlat1.xy;
    u_xlat1.xy = (u_xlatb3.y) ? u_xlat15.xy : u_xlat1.xy;
    u_xlat15.xy = (-phase0_Input0_6[2].yx) + phase0_Input0_6[3].yx;
    u_xlat2.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[2].xy);
    u_xlat21 = dot(u_xlat2.yx, u_xlat15.xy);
    u_xlat16.x = dot(u_xlat15.xy, u_xlat15.xy);
    u_xlat16.x = float(1.0) / float(u_xlat16.x);
    u_xlat21 = u_xlat21 * u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat16.xy = (-u_xlat15.yx) * vec2(u_xlat21) + u_xlat2.xy;
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat3.x = min(u_xlat21, u_xlat1.x);
    u_xlat21 = u_xlat15.y * u_xlat2.y;
    u_xlat21 = u_xlat2.x * u_xlat15.x + (-u_xlat21);
    u_xlatb21 = u_xlat21>=0.0;
    u_xlat3.y = (u_xlatb21) ? 1.0 : u_xlat1.y;
    u_xlat15.xy = (u_xlatb3.w) ? u_xlat3.xy : u_xlat1.xy;
    u_xlat1.xy = (u_xlatb3.z) ? u_xlat15.xy : u_xlat1.xy;
    u_xlatb2 = lessThan(ivec4(4, 5, 6, 7), u_xlati0.xxxx);
    u_xlat0.xw = (-phase0_Input0_6[3].yx) + phase0_Input0_6[4].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[3].xy);
    u_xlat3.x = dot(u_xlat15.yx, u_xlat0.xw);
    u_xlat10 = dot(u_xlat0.xw, u_xlat0.xw);
    u_xlat10 = float(1.0) / float(u_xlat10);
    u_xlat3.x = u_xlat10 * u_xlat3.x;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat0.wx) * u_xlat3.xx + u_xlat15.xy;
    u_xlat3.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat1.x, u_xlat3.x);
    u_xlat21 = u_xlat0.w * u_xlat15.y;
    u_xlat0.x = u_xlat15.x * u_xlat0.x + (-u_xlat21);
    u_xlatb0 = u_xlat0.x>=0.0;
    u_xlat3.y = (u_xlatb0) ? 1.0 : u_xlat1.y;
    u_xlat0.xw = (u_xlatb2.x) ? u_xlat3.xy : u_xlat1.xy;
    u_xlat0.xw = (u_xlatb3.w) ? u_xlat0.xw : u_xlat1.xy;
    u_xlat1.xy = (-phase0_Input0_6[4].yx) + phase0_Input0_6[5].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[4].xy);
    u_xlat3.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat10 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat10 = float(1.0) / float(u_xlat10);
    u_xlat3.x = u_xlat10 * u_xlat3.x;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat1.yx) * u_xlat3.xx + u_xlat15.xy;
    u_xlat3.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat0.x, u_xlat3.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat3.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.y) ? u_xlat3.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.x) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat1.xy = (-phase0_Input0_6[5].yx) + phase0_Input0_6[6].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[5].xy);
    u_xlat2.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat3.x = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat3.x = float(1.0) / float(u_xlat3.x);
    u_xlat2.x = u_xlat2.x * u_xlat3.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat3.xy = (-u_xlat1.yx) * u_xlat2.xx + u_xlat15.xy;
    u_xlat2.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = min(u_xlat0.x, u_xlat2.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat3.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.z) ? u_xlat3.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.y) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat1.xy = (-phase0_Input0_6[6].yx) + phase0_Input0_6[7].yx;
    u_xlat15.xy = vs_TEXCOORD0.xy + (-phase0_Input0_6[6].xy);
    u_xlat2.x = dot(u_xlat15.yx, u_xlat1.xy);
    u_xlat9 = dot(u_xlat1.xy, u_xlat1.xy);
    u_xlat9 = float(1.0) / float(u_xlat9);
    u_xlat2.x = u_xlat9 * u_xlat2.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat2.xy = (-u_xlat1.yx) * u_xlat2.xx + u_xlat15.xy;
    u_xlat2.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat2.x = min(u_xlat0.x, u_xlat2.x);
    u_xlat8 = u_xlat1.y * u_xlat15.y;
    u_xlat1.x = u_xlat15.x * u_xlat1.x + (-u_xlat8);
    u_xlatb1 = u_xlat1.x>=0.0;
    u_xlat2.y = (u_xlatb1) ? 1.0 : u_xlat0.w;
    u_xlat1.xy = (u_xlatb2.w) ? u_xlat2.xy : u_xlat0.xw;
    u_xlat0.xw = (u_xlatb2.z) ? u_xlat1.xy : u_xlat0.xw;
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat1.x = vs_THICKNESS0 + vs_RADIUS0;
    u_xlat8 = (-u_xlat0.w) * u_xlat0.x + u_xlat1.x;
    u_xlatb8 = u_xlat8<0.0;
    if(u_xlatb8){discard;}
    u_xlat8 = (-u_xlat1.x) + vs_RADIUS0;
    u_xlat1.x = u_xlat0.w * u_xlat0.x + (-u_xlat1.x);
    u_xlat8 = float(1.0) / u_xlat8;
    u_xlat1.x = u_xlat8 * u_xlat1.x;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat8 = u_xlat1.x * -2.0 + 3.0;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat1.x = u_xlat1.x * u_xlat8;
    u_xlat1.x = u_xlat1.x * vs_FILLCOLOR0.w;
    u_xlat16_5.xyz = (u_xlati0.z != 0) ? vs_FILLCOLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_26 = (u_xlati0.z != 0) ? u_xlat1.x : 0.0;
    u_xlat0.x = u_xlat0.w * u_xlat0.x + (-vs_RADIUS0);
    u_xlat0.x = abs(u_xlat0.x) + (-vs_THICKNESS0);
    u_xlat14 = float(1.0) / (-vs_THICKNESS0);
    u_xlat0.x = u_xlat14 * u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat14 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat14;
    u_xlat0.x = u_xlat0.x * vs_COLOR0.w;
    u_xlat16_6.xyz = (u_xlati0.y != 0) ? vs_COLOR0.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_27 = (u_xlati0.y != 0) ? u_xlat0.x : 0.0;
    u_xlat0.xyz = vec3(u_xlat16_26) * u_xlat16_5.xyz;
    u_xlat21 = (-u_xlat16_27) + 1.0;
    u_xlat0.xyz = vec3(u_xlat21) * u_xlat0.xyz;
    u_xlat0.xyz = u_xlat16_6.xyz * vec3(u_xlat16_27) + u_xlat0.xyz;
    u_xlat1.w = u_xlat16_26 * u_xlat21 + u_xlat16_27;
    u_xlat21 = float(1.0) / float(u_xlat1.w);
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat0.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 14381 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}